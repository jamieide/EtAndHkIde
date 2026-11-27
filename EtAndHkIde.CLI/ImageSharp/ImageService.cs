using EtAndHkIde.Archive;
using EtAndHkIde.Archive.Models;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Metadata.Profiles.Iptc;
using SixLabors.ImageSharp.Processing;

namespace EtAndHkIde.CLI.ImageSharp
{
    internal class ImageService
    {
        private readonly ArchiveDbContext _dbContext;
        private string _targetDirectory = string.Empty;

        public ImageService(ArchiveDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task ExecuteAsync(string targetDirectory)
        {
            if (!Directory.Exists(targetDirectory))
            {
                throw new Exception($"Target directory '{targetDirectory}' does not exist.");
            }
            _targetDirectory = targetDirectory;

            var imageContentTypes = new HashSet<string> { "image/jpeg", "image/jpg", "image/png", "image/tiff" };

            var items = _dbContext.CollectionItem
                .Include(x => x.Item).ThenInclude(x => x.Attachments)
                .Select(x => x.Item);

            foreach (var item in items)
            {
                foreach (var attachment in item.Attachments)
                {
                    if (!imageContentTypes.Contains(attachment.ContentType) || string.IsNullOrEmpty(attachment.Path))
                    {
                        continue;
                    }
                    if (!File.Exists(attachment.Path))
                    {
                        // TODO at least log
                        // failed on banker
                        continue;
                    }
                    using Image image = Image.Load(attachment.Path);

                    attachment.Thumbnail = await GenerateThumbnailAsync(attachment, image);
                    attachment.Display = await GenerateDisplayImageAsync(item, attachment, image);
                }

                // For now, grab the first attachment thumbnail for the item thumbnail
                var candidate = item.Attachments
                    .FirstOrDefault(x => !string.IsNullOrEmpty(x.Thumbnail));
                if (candidate != null)
                {
                    item.Thumbnail = candidate.Thumbnail;
                }

                await _dbContext.SaveChangesAsync();
            }
        }

        private async Task<string> GenerateThumbnailAsync(Attachment attachment, Image image)
        {
            const int maxDimension = 320;

            var thumb = image.Clone(context =>
            {
                context.AutoOrient();
                context.Resize(new ResizeOptions
                {
                    Size = new Size(maxDimension, maxDimension),
                    Mode = ResizeMode.Crop,
                    Position = AnchorPositionMode.TopLeft
                });
            });

            try
            {
                var fileName = $"{attachment.Key}-thumb.webp";
                var outputPath = Path.Combine(_targetDirectory, fileName);

                await thumb.SaveAsync(
                    outputPath,
                    new WebpEncoder
                    {
                        Quality = 80
                    });

                return fileName;
            }
            catch
            {
                throw;
            }
        }

        private async Task<string> GenerateDisplayImageAsync(Item item, Attachment attachment, Image image)
        {
            const int maxDimension = 3600;

            var display = image;
            if (image.Width > maxDimension || image.Height > maxDimension)
            {
                display = image.Clone(context =>
                {
                    context.AutoOrient();
                    context.Resize(new ResizeOptions
                    {
                        Size = new Size(maxDimension, maxDimension),
                        Mode = ResizeMode.Max
                    });
                });
            }

            SetMetadata(item, image);

            try
            {
                var filename = $"{attachment.Key}.jpg";
                var outputPath = Path.Combine(_targetDirectory, filename);

                await display.SaveAsync(
                    outputPath,
                    new JpegEncoder
                    {
                        Quality = 90
                    });

                return filename;
            }
            catch
            {
                throw;
            }
        }
        private void SetMetadata(Item item, Image image)
        {
            // IPTC
            var iptc = image.Metadata.IptcProfile ?? new IptcProfile();
            var iptcCaption = iptc.GetValues(IptcTag.Caption).FirstOrDefault();
            if (string.IsNullOrEmpty(iptcCaption?.Value))
            {
                var abstractContent = item.Abstract.Length > 500 ? item.Abstract.Substring(0, 500) : item.Abstract;
                var caption = $"{abstractContent}{Environment.NewLine}Source: {item.Citation}";
                iptc.SetValue(IptcTag.Caption, caption);
            }
            image.Metadata.IptcProfile = iptc;

            // XMP
            // TODO -- I'm not sure it's worth the effort.
        }
    }

}
