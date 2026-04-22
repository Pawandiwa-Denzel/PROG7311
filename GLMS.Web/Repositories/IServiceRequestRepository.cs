using GLMS.Web.Models;

public interface IServiceRequestRepository
{
    Task<List<ServiceRequest>> GetAllAsync();
    Task AddAsync(ServiceRequest request);
}