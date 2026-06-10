using Xunit;

namespace pagamento.api.tests.Configurations
{
    [CollectionDefinition(nameof(InMemoryCollection))]
    public class InMemoryCollection : ICollectionFixture<InMemoryBaseFixture> { }
}
