using System;
using System.Collections.Generic;
using System.Linq;

namespace EtAndHkIde.Web.Data
{
    public sealed class ArchiveCatalog
    {
        private CollectionSummary _rootCollection;
        private Dictionary<string, CollectionSummary> _collectionsByKey;

        private ArchiveCatalog() { }

        public CollectionSummary RootCollection => _rootCollection;

        public CollectionSummary GetByKey(string collectionKey)
        {
            if (!_collectionsByKey.TryGetValue(collectionKey, out var collectionSummary))
            {
                return null;
            }
            return collectionSummary;
        }

        public IEnumerable<CollectionSummary> GetPathByKey(string collectionKey)
        {
            if (!_collectionsByKey.TryGetValue(collectionKey, out var collectionSummary))
            {
                return Enumerable.Empty<CollectionSummary>();
            }
            var stack = new Stack<CollectionSummary>();
            var node = collectionSummary;
            while (node != null)
            {
                stack.Push(node);
                node = node.Parent;
            }
            return stack;
        }

        public static ArchiveCatalog Build(List<CollectionSummaryDTO> dtos, string rootKey, string topicKey)
        {
            var archive = new ArchiveCatalog();

            var collectionSummaries = dtos
                .Select(x => new CollectionSummary
                {
                    Key = x.Key,
                    ItemCount = x.ItemCount,
                    Name = x.Key switch
                    {
                        _ when x.Key == rootKey => "Collections",
                        _ when x.Key == topicKey => "Topics",
                        _ => x.Name
                    }
                });

            archive._collectionsByKey = collectionSummaries
                .ToDictionary(k => k.Key, v => v, StringComparer.OrdinalIgnoreCase);

            archive._rootCollection = archive._collectionsByKey[rootKey];

            // build parent-child relationship
            foreach (var dto in dtos)
            {
                if (!string.IsNullOrEmpty(dto.ParentKey))
                {
                    var node = archive._collectionsByKey[dto.Key];
                    var parent = archive._collectionsByKey[dto.ParentKey];
                    node.Parent = parent;
                    parent.Children.Add(node);
                }
            }

            return archive;
        }
    }
}
