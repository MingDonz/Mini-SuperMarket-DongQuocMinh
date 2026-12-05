
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        // ==========================================
        // DỮ LIỆU MẪU IN-MEMORY
        // ==========================================

        private static readonly List<Customer> _customers = new()
        {
            new Customer
            {
                CustomerId = 1,
                CustomerName = "Nguyễn Văn A",
                PhoneNumber = "0901122334",
                Address = "Quận 1, TP. HCM",
                RewardPoints = 150,
                MembershipRank = "Vàng"
            },
            new Customer
            {
                CustomerId = 2,
                CustomerName = "Trần Thị B",
                PhoneNumber = "0918877665",
                Address = "Quận 3, TP. HCM",
                RewardPoints = 50,
                MembershipRank = "Bạc"
            },
            new Customer
            {
                CustomerId = 3,
                CustomerName = "Lê Văn C",
                PhoneNumber = "0983344556",
                Address = "Quận Gò Vấp, TP. HCM",
                RewardPoints = 10,
                MembershipRank = "Chuẩn"
            },
            new Customer
            {
                CustomerId = 4,
                CustomerName = "Phạm Hồng Nhung",
                PhoneNumber = "0988456789",
                Address = "Quận Bình Thạnh, TP. HCM",
                RewardPoints = 520,
                MembershipRank = "Bạch Kim"
            },
            new Customer
            {
                CustomerId = 5,
                CustomerName = "Võ Thành Nam",
                PhoneNumber = "0909567890",
                Address = "Quận Phú Nhuận, TP. HCM",
                RewardPoints = 80,
                MembershipRank = "Bạc"
            }
        };


        // ==========================================
        // 1. READ - LẤY DANH SÁCH KHÁCH HÀNG
        // GET: api/customers
        // ==========================================

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_customers);
        }


        // ==========================================
        // 2. READ - LẤY KHÁCH HÀNG THEO ID
        // GET: api/customers/{id}
        // ==========================================

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id
            );

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            return Ok(customer);
        }


        // ==========================================
        // 3. SEARCH - TÌM KIẾM KHÁCH HÀNG
        // GET: api/customers/search?keyword=...
        // ==========================================

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!"
                });
            }

            keyword = keyword.Trim();

            var result = _customers
                .Where(c =>
                    (!string.IsNullOrEmpty(c.CustomerName) &&
                     c.CustomerName.Contains(
                         keyword,
                         StringComparison.OrdinalIgnoreCase
                     ))
                    ||
                    (!string.IsNullOrEmpty(c.PhoneNumber) &&
                     c.PhoneNumber.Contains(
                         keyword,
                         StringComparison.OrdinalIgnoreCase
                     ))
                )
                .ToList();

            return Ok(result);
        }


        // ==========================================
        // 4. CREATE - THÊM KHÁCH HÀNG
        // POST: api/customers
        // ==========================================

        [HttpPost]
        public IActionResult Create([FromBody] Customer newCustomer)
        {
            if (newCustomer == null)
            {
                return BadRequest(new
                {
                    message = "Dữ liệu khách hàng không hợp lệ!"
                });
            }

            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName) ||
                string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên khách hàng và số điện thoại không được để trống!"
                });
            }

            newCustomer.CustomerName = newCustomer.CustomerName.Trim();
            newCustomer.PhoneNumber = newCustomer.PhoneNumber.Trim();

            // Kiểm tra trùng số điện thoại
            bool isPhoneExists = _customers.Any(
                c => c.PhoneNumber == newCustomer.PhoneNumber
            );

            if (isPhoneExists)
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại trong hệ thống!"
                });
            }

            // Tự động tăng ID
            newCustomer.CustomerId = _customers.Count > 0
                ? _customers.Max(c => c.CustomerId) + 1
                : 1;

            _customers.Add(newCustomer);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCustomer.CustomerId },
                newCustomer
            );
        }


        // ==========================================
        // 5. UPDATE - CẬP NHẬT KHÁCH HÀNG
        // PUT: api/customers/{id}
        // ==========================================

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Customer updateCustomer)
        {
            if (updateCustomer == null)
            {
                return BadRequest(new
                {
                    message = "Dữ liệu cập nhật không hợp lệ!"
                });
            }

            var customer = _customers.FirstOrDefault(
                c => c.CustomerId == id
            );

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần sửa!"
                });
            }

            if (string.IsNullOrWhiteSpace(updateCustomer.CustomerName) ||
                string.IsNullOrWhiteSpace(updateCustomer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên khách hàng và số điện thoại không được để trống!"
                });
            }

            updateCustomer.CustomerName = updateCustomer.CustomerName.Trim();
            updateCustomer.PhoneNumber = updateCustomer.PhoneNumber.Trim();

            // Kiểm tra số điện thoại có thuộc khách hàng khác không
            bool isPhoneExists = _customers.Any(
                c => c.PhoneNumber == updateCustomer.PhoneNumber
                     && c.CustomerId != id
            );

            if (isPhoneExists)
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã được khách hàng khác sử dụng!"
                });
            }

            // Cập nhật thông tin
            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;

            return NoContent();
        }


        // ==========================================
        // 6. DELETE - XÓA KHÁCH HÀNG
        // DELETE: api/customers/{id}
        // ==========================================

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            _customers.Remove(customer);
            return NoContent();
        }
    }
}

