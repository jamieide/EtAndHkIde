using Microsoft.AspNetCore.Mvc.ApiExplorer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EtAndHkIde.Web.Data
{
    // TODO 
    public class ArchiveViewModel
    {
        private ArchiveViewModel() { }

        public Dictionary<string, CollectionSummaryViewModel> GroupsByKey { get; private set; }
        public Dictionary<string, List<CollectionSummaryViewModel>> PathsByKey { get; private set; }

        public CollectionSummaryViewModel Collections { get; private set; }
        public CollectionSummaryViewModel Topics { get; private set; }


        public static ArchiveViewModel Build(List<CollectionSummaryDTO> dtos, string archiveKey, string topicKey)
        {
            // TODO move to method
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

            // build parent-child relationship
            foreach (var dto in dtos)
            {
                var node = archive.GroupsByKey[dto.Key];
                if (archive.GroupsByKey.TryGetValue(dto.ParentKey, out var parent))
                {
                    node.Parent = parent;
                    parent.Children.Add(node);
                }
            }

            // split Collections and Topics trees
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
            BuildPaths(archive);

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

        private static void BuildPaths(ArchiveViewModel archive)
        {
            archive.PathsByKey = new Dictionary<string, List<CollectionSummaryViewModel>>(StringComparer.OrdinalIgnoreCase);
            foreach(var kvp in archive.GroupsByKey)
            {
                var nodes = new List<CollectionSummaryViewModel>();
                var node = kvp.Value;
                while (node is not null)
                {
                    nodes.Add(node);
                    node = node.Parent;
                }

                nodes.Reverse();
                archive.PathsByKey.Add(kvp.Key, nodes);
            }
        }

    }
}
