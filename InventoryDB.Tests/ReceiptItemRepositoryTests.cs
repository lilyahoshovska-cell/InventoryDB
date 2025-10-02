using System.Threading.Tasks;
using Xunit;
using InventoryDB.DAL.EF;
using InventoryDB.Domain;

namespace InventoryDB.Tests
{
    public class ReceiptItemRepositoryTests
    {
        [Fact]
        public async Task AddReceiptItem_ShouldSave()
        {
            using (var db = TestHelper.GetInMemoryDbContext())
            {
                var category = new Category { CategoryName = "Food" };
                db.Categories.Add(category);

                var product = new Product { ProductName = "Milk", Category = category, Quantity = 10 };
                db.Products.Add(product);

                var role = new Role { RoleName = "Receiver" };
                db.Roles.Add(role);

                var user = new User { Username = "john", PasswordHash = "123", Role = role };
                db.Users.Add(user);

                var supplier = new Supplier { SupplierName = "Silpo" };
                db.Suppliers.Add(supplier);

                var status = new ReceiptStatus { StatusName = "Pending" };
                db.ReceiptStatuses.Add(status);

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

                var repo = new ReceiptItemRepository(db);
                await repo.AddAsync(new ReceiptItem { ReceiptId = receipt.ReceiptId, ProductId = product.ProductId, Quantity = 3 });
                var list = await repo.GetAllAsync();
                Assert.Single(list);
            }
        }
    }
}