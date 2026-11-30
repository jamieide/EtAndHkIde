using EtAndHkIde.Archive.Models;

namespace EtAndHkIde.Archive.Utilities
{
    public class CollectionNode
    {
        private List<CollectionNode> _children = [];

        internal CollectionNode(Collection collection, CollectionNode? parent)
        {
            Collection = collection;
            if (parent != null)
            {
                Parent = parent;
                parent._children.Add(this);
            }
        }

        public Collection Collection { get; }
        public CollectionNode? Parent { get; } = null;
        public IReadOnlyList<CollectionNode> Children => _children;

    }

    public class CollectionTree
    {
        private readonly Dictionary<string, CollectionNode> _byKey = [];

        public CollectionTree(Collection rootCollection)
        {
            Root = new CollectionNode(rootCollection, null);
            _byKey.Add(rootCollection.Key, Root);
        }

        public CollectionNode? Get(string key) => _byKey.GetValueOrDefault(key);

        public CollectionNode Root { get; }

        internal CollectionNode Add(Collection collection)
        {
            if (_byKey.ContainsKey(collection.Key))
            {
                throw new ArgumentException($"Duplicate collection key '{collection.Key}'");
            }

            CollectionNode? parent = null;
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
        private readonly Dictionary<string, Collection> _byKey;
        private readonly ILookup<string, Collection> _byParentKey;

        public CollectionTreeFactory(IList<Collection> collections)
        {
            _byKey = collections.ToDictionary(k => k.Key);
            _byParentKey = collections.ToLookup(k =>  k.ParentKey);
        }

        public CollectionTree Build(string rootCollectionKey)
        {
            if (!_byKey.TryGetValue(rootCollectionKey, out var rootCollection))
            {
                throw new ArgumentException($"Root collection '{rootCollectionKey}' not found.");
            }
            
            var collectionTree = new CollectionTree(rootCollection);
            PopulateChildren(collectionTree, rootCollection);
            return collectionTree;
        }

        private void PopulateChildren(CollectionTree collectionTree, Collection collection)
        {
            foreach (var child in _byParentKey[collection.Key])
            {
                collectionTree.Add(child);
                PopulateChildren(collectionTree, child);
            }
        }
    }
}
