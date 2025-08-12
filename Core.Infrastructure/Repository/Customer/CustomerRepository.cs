using Core.Domain.IRepository.Customer;
using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Dapper;

namespace Core.Infrastructure.Repository.Customer
{
    public class CustomerRepository: ICustomerRepository
    {
        private readonly DapperContext _dapperContext;
        public CustomerRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<Customers>> GetAllCustomersAsync()
        {
            const string getAllCustomerQuery = @"
                        SELECT 
                            id AS Id,
                            ext_id AS ExtId,
                            customer_code AS CustomerCode,
                            credit_control_status AS CreditControlStatus,
                            approval_status AS ApprovalStatus,
                            credit_limit AS CreditLimit,
                            cpr_number AS CprNumber,
                            sijjilat_screenshot_url AS SijjilatScreenshotUrl,
                            default_address AS DefaultAddress,
                            shipping_address AS ShippingAddress,
                            billing_address AS BillingAddress,
                            city_id AS CityId,
                            is_active AS IsActive,
                            screen_id AS ScreenId,
                             ""CreatedBy"" AS CreatedBy,
                            created_at AS CreatedAt,
                             updated_by AS UpdatedBy,
                             updated_at AS UpdatedAt,
                            is_deleted AS IsDeleted
                        FROM core_schema.customer
                        WHERE is_deleted = FALSE AND is_active = TRUE;
                        ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.QueryAsync<Customers>(getAllCustomerQuery);
        }

        public async Task<Customers> GetCustomerByExtIdAsync(Guid extId)
        {
            const string getCustomerByExtIdQuery = @"
                            SELECT 
                                id AS Id,
                               ext_id AS ExtId,
                                customer_code AS CustomerCode,
                                credit_control_status AS CreditControlStatus,
                                approval_status AS ApprovalStatus,
                                credit_limit AS CreditLimit,
                                cpr_number AS CprNumber,
                                sijjilat_screenshot_url AS SijjilatScreenshotUrl,
                                default_address AS DefaultAddress,
                                shipping_address AS ShippingAddress,
                                billing_address AS BillingAddress,
                                city_id AS CityId,
                                is_active AS IsActive,
                                screen_id AS ScreenId,
                                ""CreatedBy"" AS CreatedBy,
                                created_at AS CreatedAt,
                                updated_by AS UpdatedBy,
                                updated_at AS UpdatedAt,
                                is_deleted AS IsDeleted
                            FROM core_schema.customer
                            WHERE ext_id = @ExtId AND is_deleted = FALSE AND is_active = TRUE;";
            using var connection = _dapperContext.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Customers>(getCustomerByExtIdQuery, new { ExtId = extId });
        }

        public async Task<int> CreateCustomerAsync(Customers customer)
        {
            const string createCustomerQuery = @"
        INSERT INTO core_schema.customer (
            ext_id, customer_code, credit_control_status, approval_status, 
            credit_limit, cpr_number, sijjilat_screenshot_url,
            default_address, shipping_address, billing_address,
            city_id, is_active, is_deleted, screen_id,  ""CreatedBy"", created_at,updated_by,updated_at
        )
        VALUES (
            @ExtId, @CustomerCode, @CreditControlStatus, @ApprovalStatus,
            @CreditLimit, @CprNumber, @SijjilatScreenshotUrl,
            @DefaultAddress, @ShippingAddress, @BillingAddress,
            @CityId, @IsActive, @IsDeleted, @ScreenId, @CreatedBy, @CreatedAt,@UpdatedBy,@UpdatedAt
        )
        RETURNING id;
        ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(createCustomerQuery, customer);
        }

        public async Task<bool> UpdateCustomerByExtIdAsync(Customers customer)
        {
            const string updateCustomerQuery = @"
           UPDATE core_schema.customer SET
             ext_id= @ExtId,
            customer_code = @CustomerCode,
            credit_control_status = @CreditControlStatus,
            approval_status = @ApprovalStatus,
            credit_limit = @CreditLimit,
            cpr_number = @CprNumber,
            sijjilat_screenshot_url = @SijjilatScreenshotUrl,
            default_address = @DefaultAddress,
            shipping_address = @ShippingAddress,
            billing_address = @BillingAddress,
            city_id = @CityId,
            is_active = @IsActive,
            screen_id = @ScreenId,
            updated_by =@UpdatedBy,
            updated_at =@UpdatedAt
            WHERE ext_Id = @ExtId;
        ";
            using var connection = _dapperContext.CreateConnection();
            var result = await connection.ExecuteAsync(updateCustomerQuery, customer);
            return result > 0;
        }

        public async Task<bool> DeleteCustomerByExtIdAsync(Guid extId)
        {
            const string deleteCustomerQuery = "UPDATE core_schema.customer SET is_deleted = TRUE WHERE ext_Id = @ExtId";
            using var connection = _dapperContext.CreateConnection();
            var result = await connection.ExecuteAsync(deleteCustomerQuery, new { ExtId = extId });
            return result > 0;
        }
    }
}
