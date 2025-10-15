using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Interfaces;
using OnlinePharmacyPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace OnlinePharmacyPortal.Services.Implementations
{
    public class AddressService : IAddressService
    {
        private readonly PharmacyDbContext _context;
        private readonly ILogger<AddressService> _logger;

        public AddressService(PharmacyDbContext context, ILogger<AddressService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Address>> GetByUserIdAsync(int userId)
        {
            return await _context.Addresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault)
                .ThenByDescending(a => a.Id)
                .ToListAsync();
        }

        public async Task<Address> GetByIdAsync(int id)
        {
            return await _context.Addresses.FindAsync(id);
        }

        public async Task<Address> CreateAsync(Address address)
        {
            _logger.LogInformation("Creating address for user: {UserId}, Label: {Label}", address.UserId, address.Label);
            
            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Address created successfully with ID: {AddressId}", address.Id);
            return address;
        }

        public async Task<Address> UpdateAsync(Address address)
        {
            _context.Entry(address).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return address;
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting address with ID: {AddressId}", id);
            
            var address = await _context.Addresses.FindAsync(id);
            if (address != null)
            {
                _context.Addresses.Remove(address);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Address deleted successfully: {AddressId}", id);
            }
            else
            {
                _logger.LogWarning("Address not found for deletion: {AddressId}", id);
            }
        }

        public async Task SetDefaultAsync(int id)
        {
            _logger.LogInformation("Setting default address: {AddressId}", id);
            
            var address = await _context.Addresses.FindAsync(id);
            if (address != null)
            {
                // Remove default from all other addresses for this user
                var userAddresses = await _context.Addresses
                    .Where(a => a.UserId == address.UserId)
                    .ToListAsync();
                
                foreach (var addr in userAddresses)
                {
                    addr.IsDefault = addr.Id == id;
                }
                
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Default address set successfully for user: {UserId}", address.UserId);
            }
            else
            {
                _logger.LogWarning("Address not found for setting default: {AddressId}", id);
            }
        }
    }
}