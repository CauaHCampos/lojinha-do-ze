using Xunit;

namespace pedido.api.tests.Configurations
{
    [CollectionDefinition(nameof(InMemoryCollection))]
    public class InMemoryCollection : ICollectionFixture<InMemoryBaseFixture> { }
}
