using System.Threading.Tasks;
using Xunit;
using Microsoft.EntityFrameworkCore;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;

namespace InventoryDB.Tests
{
    public class ReceiptRepositoryTests
    {
        [Fact]
        public async Task AddReceipt_ShouldSaveWithItems()
        {
            using (var db = TestHelper.GetInMemoryDbContext())
            {
                var role = new Role { RoleName = "Receiver" };
                db.Roles.Add(role);

                var user = new User { Username = "receiver", PasswordHash = "123", Role = role };
                db.Users.Add(user);

                var supplier = new Supplier { SupplierName = "ATB" };
                db.Suppliers.Add(supplier);

                var status = new ReceiptStatus { StatusName = "Pending" };
                db.ReceiptStatuses.Add(status);

                var category = new Category { CategoryName = "Food" };
                db.Categories.Add(category);

                var product = new Product { ProductName = "Apple", Category = category, Quantity = 0 };
                db.Products.Add(product);

                db.SaveChanges();

                var receipt = new Receipt
                {
                    UserId = user.UserId,
                    SupplierId = supplier.SupplierId,
                    StatusId = status.StatusId,
                    ReceiptDate = System.DateTime.Now
                };
                db.Receipts.Add(receipt);
                db.SaveChanges();

                db.ReceiptItems.Add(new ReceiptItem { ReceiptId = receipt.ReceiptId, ProductId = product.ProductId, Quantity = 10 });
                db.SaveChanges();

                var repo = new ReceiptRepository(db);
                var r = await repo.GetWithItemsAsync(receipt.ReceiptId);

                Assert.NotNull(r);
                Assert.Single(r.Items);
            }
        }
    }
}