using Xunit;

namespace produto.api.tests.Configurations
{
    [CollectionDefinition(nameof(InMemoryCollection))]
    public class InMemoryCollection : ICollectionFixture<InMemoryBaseFixture> { }
}
