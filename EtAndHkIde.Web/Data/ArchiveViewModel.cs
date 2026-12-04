using Microsoft.AspNetCore.Mvc.ApiExplorer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EtAndHkIde.Web.Data
{
    public class ArchiveViewModel
    {
        public Dictionary<string, CollectionSummaryViewModel> GroupsByKey { get; set; }
        public CollectionSummaryViewModel Collections { get; set; }
        public CollectionSummaryViewModel Topics { get; set; }

        public static ArchiveViewModel Build(List<CollectionSummaryDTO> dtos, string archiveKey, string topicKey)
        {
            var archive = new ArchiveViewModel();
            archive.GroupsByKey = dtos
                .Select(x => new CollectionSummaryViewModel
                {
                    Key = x.Key,
                    ItemCount = x.ItemCount,
                    Name = x.Key switch
                    {
                        _ when x.Key == archiveKey => "Collections",
                        _ when x.Key == topicKey => "Topics",
                        _ => x.Name
                    }
                }).ToDictionary(k => k.Key, v => v, StringComparer.OrdinalIgnoreCase);

            foreach (var dto in dtos)
            {
                var node = archive.GroupsByKey[dto.Key];
                if (archive.GroupsByKey.TryGetValue(dto.ParentKey, out var parent))
                {
                    node.Parent = parent;
                    parent.Children.Add(node);
                }
            }

            archive.Topics = archive.GroupsByKey[archiveKey]
                .Children
                .Single(x => x.Key == topicKey);
            archive.Topics.Parent = null;
            archive.Collections = archive.GroupsByKey[archiveKey];
            archive.Collections.Children.Remove(archive.Topics);

            SetGroupType(archive.Collections, GroupType.Collection);
            SetGroupType(archive.Topics, GroupType.Topic);

            SetTotalItemCount(archive.Collections);
            SetTotalItemCount(archive.Topics);

            return archive;
        }

        private static void SetGroupType(CollectionSummaryViewModel node, GroupType groupType)
        {
            node.GroupType = groupType;
            node.TotaltemCount = node.ItemCount + node.Children.Sum(x => 1 + x.TotaltemCount);
            foreach (var child in node.Children)
            {
                SetGroupType(child, groupType);
            }
        }

        private static int SetTotalItemCount(CollectionSummaryViewModel group)
        {
            var total = group.ItemCount;
            foreach (var child in group.Children)
            {
                total += SetTotalItemCount(child);
            }
            group.TotaltemCount = total;
            return total;
        }
    }
}
