using System;
using System.Data.SQLite;

namespace Pet_Cafe
{
    internal static class OrderTotals
    {
        public static decimal ChangeItem(int orderId, int menuId, int quantity, bool remove)
        {
            if (!remove && quantity <= 0) throw new ArgumentOutOfRangeException("quantity");
            using (var db = new SQLiteConnection(Program.ConnectionString))
            {
                db.Open();
                using (var tx = db.BeginTransaction())
                using (var cmd = new SQLiteCommand(db))
                {
                    cmd.Transaction = tx;
                    cmd.Parameters.AddWithValue("@order", orderId);
                    cmd.Parameters.AddWithValue("@menu", menuId);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.CommandText = remove
                        ? "DELETE FROM OrderDetails WHERE OrderID=@order AND MenuItemID=@menu"
                        : @"INSERT INTO OrderDetails(OrderID, MenuItemID, Quantity, Subtotal)
                            SELECT @order, MenuItemID, @quantity, round(Price * @quantity, 2)
                            FROM MenuItems WHERE MenuItemID=@menu";
                    if (cmd.ExecuteNonQuery() == 0 && !remove)
                        throw new InvalidOperationException("This menu item is no longer available.");
                    cmd.CommandText = @"UPDATE orders SET TotalAmount=(
                        SELECT coalesce(sum(cast(round(Subtotal*100) AS INTEGER)),0)/100.0
                        FROM OrderDetails WHERE OrderID=@order) WHERE OrderID=@order";
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = "SELECT TotalAmount FROM orders WHERE OrderID=@order";
                    decimal total = Convert.ToDecimal(cmd.ExecuteScalar());
                    tx.Commit();
                    return total;
                }
            }
        }
    }
}
