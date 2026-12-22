using IKP.Client.Api.Models.Requests.Query;
using IKP.Client.Api.Models.Responses.Query;
using IKP.Client.Api.Services;
using IKP.Client.Updates.Models.Responses;

namespace IKP.Client.Updates.Services;

/// <summary>
/// The catalogue of updates and product versions.
/// </summary>
public sealed class UpdatesApi(ApiClient client)
{
    /// <summary>
    /// Reads the products of the catalogue.
    /// </summary>
    public Task<PagedResponse<UpdateProductResponse>> GetProductsAsync(
        UniversalQueryRequest request,
        CancellationToken cancellationToken = default)
        => client.PostAsync<UniversalQueryRequest, PagedResponse<UpdateProductResponse>>(
            "api/updates/products/query", request, cancellationToken);

    /// <summary>
    /// Reads the versions of a product.
    /// </summary>
    public Task<PagedResponse<UpdateVersionResponse>> GetVersionsAsync(
        Guid productId,
        UniversalQueryRequest request,
        CancellationToken cancellationToken = default)
        => client.PostAsync<UniversalQueryRequest, PagedResponse<UpdateVersionResponse>>(
            "api/updates/versions/query", BuildVersionsRequest(productId, request), cancellationToken);

    /// <summary>
    /// Reads the products and versions available for the client.
    /// </summary>
    public Task<IReadOnlyList<AvailableUpdateResponse>> GetAvailableAsync(CancellationToken cancellationToken = default)
        => client.GetAsync<IReadOnlyList<AvailableUpdateResponse>>("api/updates/available", cancellationToken);

    /// <summary>
    /// Downloads a published update package.
    /// </summary>
    public Task DownloadVersionAsync(
        Guid versionId,
        string filePath,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
        => client.DownloadToFileAsync(
            "api/updates/available/versions/" + versionId + "/download",
            filePath,
            progress,
            cancellationToken);

    /// <summary>
    /// Reads the identifiers of the products available to a specified user.
    /// This administrative operation requires UpdatesRead.
    /// </summary>
    public Task<IReadOnlyList<Guid>> GetAllowedProductIdsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
        => client.GetAsync<IReadOnlyList<Guid>>(
            "api/updates/access/users/" + userId, cancellationToken);

    /// <summary>
    /// Checks whether the authenticated user is allowed to use the product identified by its code.
    /// Does not require the user to have update-catalogue read permissions.
    /// </summary>
    public Task<bool> IsUserAllowedAsync(
        Guid userId,
        string productCode,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("The user identifier is empty.", nameof(userId));

        ArgumentException.ThrowIfNullOrWhiteSpace(productCode);

        return client.GetAsync<bool>(
            "api/updates/access/me/products/" + Uri.EscapeDataString(productCode.Trim()),
            cancellationToken);
    }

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
