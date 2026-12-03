using EtAndHkIde.Archive.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EtAndHkIde.Web.Data
{
    public class CollectionNode
    {
        private List<CollectionNode> _children = [];

        internal CollectionNode(CollectionSummaryViewModel collection, CollectionNode parent)
        {
            Collection = collection;
            if (parent != null)
            {
                Parent = parent;
                parent._children.Add(this);
            }
        }

        public CollectionSummaryViewModel Collection { get; }
        public CollectionNode Parent { get; } = null;
        public IReadOnlyList<CollectionNode> Children => _children;

        public bool HasChildren => _children.Count > 0;
    }

    public class CollectionTree
    {
        private readonly Dictionary<string, CollectionNode> _byKey = new(StringComparer.OrdinalIgnoreCase);

        public CollectionTree(CollectionSummaryViewModel rootCollection)
        {
            Root = new CollectionNode(rootCollection, null);
            _byKey.Add(rootCollection.Key, Root);
        }

        public CollectionNode Get(string key) => _byKey.GetValueOrDefault(key);

        public CollectionNode Root { get; }

        internal CollectionNode Add(CollectionSummaryViewModel collection)
        {
            if (_byKey.ContainsKey(collection.Key))
            {
                throw new ArgumentException($"Duplicate collection key '{collection.Key}'");
            }

            CollectionNode parent = null;
            if (!string.IsNullOrEmpty(collection.ParentKey))
            {
                if (_byKey.TryGetValue(collection.ParentKey, out var outParent))
                {
                    parent = outParent;
                }
                else
                {
                    throw new ArgumentException($"Parent key '{collection.ParentKey}' not found.");
                }
            }

            var node = new CollectionNode(collection, parent);
            _byKey.Add(collection.Key, node);
            return node;
        }
    }

    public class CollectionTreeFactory
    {
        private readonly Dictionary<string, CollectionSummaryViewModel> _byKey;
        private readonly ILookup<string, CollectionSummaryViewModel> _byParentKey;

        public CollectionTreeFactory(IList<CollectionSummaryViewModel> collections)
        {
            _byKey = collections.ToDictionary(k => k.Key);
            _byParentKey = collections.ToLookup(k =>  k.ParentKey);
        }

        public CollectionTree Build(string rootCollectionKey, params string[] skipCollectionKeys)
        {
            if (!_byKey.TryGetValue(rootCollectionKey, out var rootCollection))
            {
                throw new ArgumentException($"Root collection '{rootCollectionKey}' not found.");
            }
            
            var collectionTree = new CollectionTree(rootCollection);
            PopulateChildren(collectionTree, rootCollection, skipCollectionKeys);
            return collectionTree;
        }

        private void PopulateChildren(CollectionTree collectionTree, CollectionSummaryViewModel collection, params string[] skipCollectionKeys)
        {
            var children = _byParentKey[collection.Key]
                .Where(x => !skipCollectionKeys.Contains(x.Key));
            foreach (var child in children)
            {
                collectionTree.Add(child);
                PopulateChildren(collectionTree, child);
            }
        }
    }
}
