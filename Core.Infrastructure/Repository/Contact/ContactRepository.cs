using Core.Domain.IRepository.Contact;
using Core.Domain.Models.Entity;
using Core.Infrastructure.DbConnection;
using Dapper;

namespace Core.Infrastructure.Repository.Contact
{
    public class ContactRepository : IContactRepository
    {
        private readonly DapperContext _dapperContext;
        public ContactRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<Contacts>> GetAllContactAsync()
        {
            var getAllContactQuery = @"
            SELECT 
                id                  AS Id,
                ext_id              AS ExtId,
                contact_owner       AS ContactOwner,
                lead_source_id      AS LeadSourceId,
                cust_id             AS CustId,
                currency            AS Currency,
                first_name          AS FirstName,
                last_name           AS LastName,
                account_name        AS AccountName,
                job_title_id        AS JobTitleId,
                email               AS Email,
                secondary_email     AS SecondaryEmail,
                vat_id              AS VatId,
                contact_type_id     AS ContactTypeId,
                shareholder         AS Shareholder,
                department_id       AS DepartmentId,
                phone               AS Phone,
                home_phone          AS HomePhone,
                other_phone         AS OtherPhone,
                fax                 AS Fax,
                mobile              AS Mobile,
                assistant_id        AS AssistantId,
                assistant_phone     AS AssistantPhone,
                reporting_to        AS ReportingTo,
                skype_id            AS SkypeId,
                twitter_id          AS TwitterId,
                employee_address    AS EmployeeAddress,
                city_id             AS CityId,
                customer_company_id AS CustomerCompanyId,
                source_id           AS SourceId,
                country_id          AS CountryId,
                is_delete           AS IsDeleted,
                is_active           AS IsActive,
                screen_id           AS ScreenId,
                created_by          AS CreatedBy,
                created_at          AS CreatedAt,
                updated_by          AS UpdatedBy,
                updated_at          AS UpdatedAt
            FROM erp_core.contact
            WHERE is_active = true AND is_delete = false;
            ";

            using var connection = _dapperContext.CreateConnection();
            return await connection.QueryAsync<Contacts>(getAllContactQuery);
        }

        public async Task<Contacts> GetContactByExtIdAsync(Guid extId)
        {
            var getContactbyExtIdQuery = @"
            SELECT 
                id                  AS Id,
                ext_id              AS ExtId,
                contact_owner       AS ContactOwner,
                lead_source_id      AS LeadSourceId,
                cust_id             AS CustId,
                currency            AS Currency,
                first_name          AS FirstName,
                last_name           AS LastName,
                account_name        AS AccountName,
                job_title_id        AS JobTitleId,
                email               AS Email,
                secondary_email     AS SecondaryEmail,
                vat_id              AS VatId,
                contact_type_id     AS ContactTypeId,
                shareholder         AS Shareholder,
                department_id       AS DepartmentId,
                phone               AS Phone,
                home_phone          AS HomePhone,
                other_phone         AS OtherPhone,
                fax                 AS Fax,
                mobile              AS Mobile,
                assistant_id        AS AssistantId,
                assistant_phone     AS AssistantPhone,
                reporting_to        AS ReportingTo,
                skype_id            AS SkypeId,
                twitter_id          AS TwitterId,
                employee_address    AS EmployeeAddress,
                city_id             AS CityId,
                customer_company_id AS CustomerCompanyId,
                source_id           AS SourceId,
                country_id          AS CountryId,
                is_delete           AS IsDeleted,
                is_active           AS IsActive,
                screen_id           AS ScreenId,
                created_by          AS CreatedBy,
                created_at          AS CreatedAt,
                updated_by          AS UpdatedBy,
                updated_at          AS UpdatedAt
            FROM erp_core.contact
            WHERE ext_id = @extId AND is_active = true AND is_delete = false;
            ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<Contacts>( getContactbyExtIdQuery,new { extId });
        }

        public async Task<Guid> CreateContactAsync(Contacts contact)
        {
            var createContectQuery = @"
             INSERT INTO erp_core.contact(
             	ext_id, contact_owner, lead_source_id, cust_id, currency, first_name, last_name, 
                account_name, job_title_id, email, secondary_email, vat_id, contact_type_id, 
                shareholder, department_id, phone, home_phone, other_phone, fax, mobile, assistant_id, 
                assistant_phone, reporting_to, skype_id, twitter_id, employee_address, city_id, 
                customer_company_id, source_id, country_id, is_delete, is_active, screen_id, 
                created_by, created_at, updated_by, updated_at)
             VALUES (@ExtId, @ContactOwner, @LeadSourceId, @CustId, @Currency, @FirstName, @LastName,
                @AccountName, @JobTitleId, @Email, @SecondaryEmail, @VatId, @ContactTypeId,
                @Shareholder, @DepartmentId, @Phone, @HomePhone, @OtherPhone, @Fax, @Mobile, @AssistantId,
                @AssistantPhone, @ReportingTo, @SkypeId, @TwitterId, @EmployeeAddress, @CityId,
                @CustomerCompanyId, @SourceId, @CountryId, @IsDeleted, @IsActive, @ScreenId,
                @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt) RETURNING ext_id;
               ";
            using var connection = _dapperContext.CreateConnection();
            return await connection.ExecuteScalarAsync<Guid>(createContectQuery,contact);
        }

        public async Task<bool> UpdateContactByExtIdAsync(Contacts contact)
        {
            var updateContactQuery = @"
            UPDATE erp_core.contact SET
	                    contact_owner      = @ContactOwner,
                        lead_source_id     = @LeadSourceId,
                        cust_id            = @CustId,
                        currency           = @Currency,
                        first_name         = @FirstName,
                        last_name          = @LastName,
                        account_name       = @AccountName,
                        job_title_id       = @JobTitleId,
                        email              = @Email,
                        secondary_email    = @SecondaryEmail,
                        vat_id             = @VatId,
                        contact_type_id    = @ContactTypeId,
                        shareholder        = @Shareholder,
                        department_id      = @DepartmentId,
                        phone              = @Phone,
                        home_phone         = @HomePhone,
                        other_phone        = @OtherPhone,
                        fax                = @Fax,
                        mobile             = @Mobile,
                        assistant_id       = @AssistantId,
                        assistant_phone    = @AssistantPhone,
                        reporting_to       = @ReportingTo,
                        skype_id           = @SkypeId,
                        twitter_id         = @TwitterId,
                        employee_address   = @EmployeeAddress,
                        city_id            = @CityId,
                        customer_company_id= @CustomerCompanyId,
                        source_id          = @SourceId,
                        country_id         = @CountryId,
                        is_delete          = @IsDeleted,
                        is_active          = @IsActive,
                        updated_by         = @UpdatedBy,
                        updated_at         = @UpdatedAt

               WHERE ext_id = @ExtId;
            ";
            using var connection = _dapperContext.CreateConnection();
            var result = await connection.ExecuteAsync(updateContactQuery, contact);
            return result > 0;
        }

        public async Task<bool> DeleteContactByExtIdAsync(Guid extId)
        {
            var deleteContactQuery = @"
            UPDATE erp_core.contact SET
                is_delete = true,
                is_active = false
            WHERE ext_id = @ExtId;
            ";
            using var connection = _dapperContext.CreateConnection();
            var result = await connection.ExecuteAsync(deleteContactQuery, new { extId });
            return result > 0;
        }
    }
}
