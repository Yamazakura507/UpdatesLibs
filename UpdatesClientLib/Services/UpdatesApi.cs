using IKP.Client.Api.Models.Requests.Query;
using IKP.Client.Api.Models.Responses.Query;
using IKP.Client.Api.Services;
using IKP.Client.Updates.Models.Responses;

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
        => client.PostAsync<UniversalQueryRequest, PagedResponse<UpdateVersionResponse>>("api/updates/versions/query", BuildVersionsRequest(productId, request), cancellationToken);

    /// <summary>
    /// Reads the products of the catalogue with their latest published version that are available for the client.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The products with the versions that are available for the client.</returns>
    public Task<IReadOnlyList<AvailableUpdateResponse>> GetAvailableAsync(CancellationToken cancellationToken = default)
        => client.GetAsync<IReadOnlyList<AvailableUpdateResponse>>("api/updates/available", cancellationToken);

    /// <summary>
    /// Downloads the package of the published version into the file.
    /// </summary>
    /// <param name="versionId">The identifier of the version.</param>
    /// <param name="filePath">The path of the downloaded file.</param>
    /// <param name="progress">The progress of the download.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The task of the download.</returns>
    public Task DownloadVersionAsync(Guid versionId, string filePath, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
        => client.DownloadToFileAsync("api/updates/available/versions/" + versionId + "/download", filePath, progress, cancellationToken);

    /// <summary>
    /// Reads the identifiers of the products that are available for the user.
    /// </summary>
    /// <param name="userId">The identifier of the user.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The identifiers of the products.</returns>
    public Task<IReadOnlyList<Guid>> GetAllowedProductIdsAsync(Guid userId, CancellationToken cancellationToken = default)
        => client.GetAsync<IReadOnlyList<Guid>>("api/updates/access/users/" + userId, cancellationToken);

    private static UniversalQueryRequest BuildVersionsRequest(Guid productId, UniversalQueryRequest request) => new()
    {
        Page = request.Page,
        PageSize = request.PageSize,
        Search = request.Search,
        Sorts = request.Sorts,
        Filter = new UniversalFilterGroupRequest
        {
            Conditions =
            [
                new UniversalFilterConditionRequest
                {
                    Field = "productId",
                    Operator = "Equal",
                    Value = productId.ToString()
                }
            ]
        }
    };
}
