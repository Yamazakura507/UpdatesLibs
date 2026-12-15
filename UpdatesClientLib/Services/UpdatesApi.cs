using IKP.Client.Updates.Models.Responses;
using IKP.Client.Api.Services;
using IKP.Client.Api.Models.Responses.Query;
using IKP.Client.Api.Models.Requests.Query;

namespace IKP.Client.Updates.Services;

/// <summary>
/// The catalogue of the updates and the versions of the products.
/// </summary>
public sealed class UpdatesApi(ApiClient client)
{
    /// <summary>
    /// Reads the products of the catalogue.
    /// </summary>
    /// <param name="request">The request of the query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page of the products.</returns>
    public Task<PagedResponse<UpdateProductResponse>> GetProductsAsync(UniversalQueryRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<UniversalQueryRequest, PagedResponse<UpdateProductResponse>>("api/updates/products/query", request, cancellationToken);

    /// <summary>
    /// Reads the versions of a product.
    /// </summary>
    /// <param name="productId">The identifier of the product.</param>
    /// <param name="request">The request of the query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page of the versions.</returns>
    public Task<PagedResponse<UpdateVersionResponse>> GetVersionsAsync(Guid productId, UniversalQueryRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<UniversalQueryRequest, PagedResponse<UpdateVersionResponse>>($"api/updates/products/{productId}/versions/query", request, cancellationToken);

    /// <summary>
    /// Reads the identifiers of the products that are available for the user.
    /// </summary>
    /// <param name="userId">The identifier of the user.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The identifiers of the products.</returns>
    public Task<IReadOnlyList<Guid>> GetAllowedProductIdsAsync(Guid userId, CancellationToken cancellationToken = default)
        => client.GetAsync<IReadOnlyList<Guid>>($"api/updates/access/users/{userId}", cancellationToken);
}
