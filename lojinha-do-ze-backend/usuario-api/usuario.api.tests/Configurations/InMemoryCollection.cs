using Xunit;

namespace usuario.api.tests.Configurations
{
    [CollectionDefinition(nameof(InMemoryCollection))]
    public class InMemoryCollection : ICollectionFixture<InMemoryBaseFixture> { }
}
