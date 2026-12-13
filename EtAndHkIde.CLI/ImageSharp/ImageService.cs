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

        // TODO wrap directory access and target wwwroot/zotero directory. Get path from appsettings.
        public async Task ExecuteAsync(string targetDirectory)
        {
            if (!Directory.Exists(targetDirectory))
            {
                throw new Exception($"Target directory '{targetDirectory}' does not exist.");
            }
            _targetDirectory = targetDirectory;

            Directory.Delete(_targetDirectory, true);
            Directory.CreateDirectory(_targetDirectory);

            var imageContentTypes = new HashSet<string> { "image/jpeg", "image/jpg", "image/png", "image/tiff" };

            //var items = _dbContext.CollectionItem
            //    .Include(x => x.Item)
            //    .ThenInclude(x => x.Attachments)
            //    .Select(x => x.Item);
            var items = _dbContext.Item
                .Include(x => x.Attachments)
                .ToList();

            foreach (var item in items)
            {
                foreach (var attachment in item.Attachments)
                {
                    // TODO handle only linked_file or whatever the name is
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
                    attachment.Image = await GenerateDisplayImageAsync(item, attachment, image);
                    // remove the file system path
                    attachment.Path = string.Empty;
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

            SetMetadata(item, attachment, image);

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
        private void SetMetadata(Item item, Attachment attachment, Image image)
        {
            // IPTC
            var iptc = image.Metadata.IptcProfile ?? new IptcProfile();
            var iptcCaption = iptc.GetValues(IptcTag.Caption).FirstOrDefault();
            var iptcCaptionValue = iptcCaption?.Value ?? string.Empty;

            // for galleries, read the IPTC caption and set the attachment's caption to that
            // for other types, the IPTC caption is expected to be null or "",
            // when that's the case, set the IPTC caption and the attachment caption to the citation.
            if (item.ItemContentType == ItemContentType.Gallery)
            {
                attachment.Caption = iptcCaptionValue;
            }
            // TODO caption without citation
            //else
            //{
            //    if (iptcCaptionValue == string.Empty)
            //    {
            //        iptcCaptionValue = item.Source();
            //        iptc.SetValue(IptcTag.Caption, iptcCaptionValue);
            //        image.Metadata.IptcProfile = iptc;
            //    }
            //    attachment.Caption = iptcCaptionValue;
            //}

            // XMP - not worth the effort.
        }
    }

}
