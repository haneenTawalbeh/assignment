using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Mappings.Zones;

namespace TruckTrack.Core.Mappings.Customers
{
    public static class CustomerMappings
    {
        public static CustomerDto ToCustomerDto(this Customer customer) {
            return new CustomerDto(customer.Id, customer.Name, customer.Phone, customer.Email, customer.IsActive);
        }

        public static CustomerDetailsDto ToDetailsDto(this Customer customer)
        {
            return new CustomerDetailsDto(
                customer.Id,
                customer.Name,
                customer.Phone,
                customer.Email,
                customer.IsActive,
                customer.Zones.Select(z => z.ToZoneDto(customer.Name)).ToList()
                );
        }

        public static Customer ToEntity(this CreateCustomerDto dto)
        {
            return new Customer
            {
                Name = dto.Name.Trim(),
                Phone = dto.Phone.Trim(),
                Email = dto.Email.Trim(),
                IsActive = dto.IsActive
            };
        }

        public static void ApplyUpdate(this Customer customer, UpdateCustomerDto dto) {

            customer.Name = dto.Name.Trim();
            customer.Phone = dto.Phone.Trim();
            customer.Email = dto.Email.Trim();
        }



        
    }
}
