using System;
using System.Data.SQLite;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Pet_Cafe;

class Check
{
    static BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
    static Type program = typeof(frm_Main_Menu).Assembly.GetType("Pet_Cafe.Program");
    static void Assert(bool pass, string name)
    {
        if (!pass) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }
    static void Init() { program.GetMethod("InitializeDatabase", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null,null); }
    static void Call(object control, string method, params object[] args)
    {
        control.GetType().GetMethod(method,hidden).Invoke(control,args);
    }
    static decimal Change(int id, int menu, int quantity, bool remove)
    {
        return (decimal)program.Assembly.GetType("Pet_Cafe.OrderTotals").GetMethod("ChangeItem").Invoke(null,new object[]{id,menu,quantity,remove});
    }
    static void Screens(int menuCount)
    {
        using (var main = new frm_Main_Menu())
        {
            foreach (Control c in main.Controls.Find("uC_Menu1",true))
                Call(c,"UC_Menu_Load",null,EventArgs.Empty);
            var menu = (ListView)main.Controls.Find("lvMenu",true)[0];
            Assert(menu.Items.Count == menuCount,"Menu " + menuCount);
            var reservation = main.Controls.Find("uC_Reservation1",true)[0];
            Call(reservation,"UC_Reservation_Load",null,EventArgs.Empty);
            Call(main.Controls.Find("uC_Order1",true)[0],"RefreshChoices");
            Call(main.Controls.Find("uC_Cus_List1",true)[0],"UC_Cus_List_Load",null,EventArgs.Empty);
            if (menuCount > 0)
            {
                var history = main.Controls.Find("uC_Order_history1",true)[0];
                Call(history,"load_summary",1);
                Call(history,"load_data",1);
                using (var form = new frm_Cus_History()) Call(form,"frm_Cus_History_Load",null,EventArgs.Empty);
                using (var form = new PU_reservation_summary(1)) Call(form,"PU_reservation_summary_Load",null,EventArgs.Empty);
            }
        }
    }
    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            if (File.Exists("installed.flag") || File.Exists(@"Data\pet_cafe.db")) throw new Exception("Use an empty test folder.");
            Init();
            string cs = (string)program.GetField("ConnectionString",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
            using (var db = new SQLiteConnection(cs))
            using (var cmd = new SQLiteCommand(db))
            {
                db.Open();
                foreach(string name in new[]{"customers","MenuItems","pets","orders","OrderDetails","reservations"})
                {
                    cmd.CommandText="SELECT count(*) FROM "+name;
                    Assert(Convert.ToInt32(cmd.ExecuteScalar())==0, "Empty "+name);
                }
                Screens(0);
                cmd.CommandText=File.ReadAllText(args[0]);
                cmd.ExecuteNonQuery();
                Init();
                Screens(13);
                using (var bill = new frm_Bill(1))
                    Assert((decimal)typeof(SalesReport).GetField("Total",hidden).GetValue(bill)==13000m,"Bill");
                using (var daily = new frm_report_sale(DateTime.Today))
                    Assert((decimal)typeof(SalesReport).GetField("Total",hidden).GetValue(daily)==21700m,"Daily sales");
                cmd.CommandText="PRAGMA foreign_key_check";
                Assert(cmd.ExecuteScalar()==null,"Foreign keys");
                if (args.Length>1) return 0;
                using (var customer = new PU_cus_add())
                {
                    customer.Controls.Find("txtName",true)[0].Text = "Test O'Neil";
                    customer.btnSave_Click(null,EventArgs.Empty);
                }
                using (var item = new PU_M_add())
                {
                    item.Controls.Find("txtName",true)[0].Text = "Baker's cake";
                    item.Controls.Find("txtCategory",true)[0].Text = "Bakery";
                    item.Controls.Find("txtPrice",true)[0].Text = 3.15m.ToString();
                    Call(item,"btnAdd_Click",null,EventArgs.Empty);
                }
                Init();
                using (var main = new frm_Main_Menu())
                {
                    var r = main.Controls.Find("uC_Reservation1",true)[0];
                    Call(r,"RefreshCustomers");
                    var customers = (ComboBox)r.Controls.Find("cboCustomerId",true)[0];
                    Assert(customers.Items.Count==4,"New customer selectable after reopening");
                    customers.SelectedIndex=3;
                    ((ComboBox)r.Controls.Find("cboTableNumber",true)[0]).SelectedIndex=0;
                    r.Controls.Find("txtTime",true)[0].Text="14:30:00";
                    Assert((bool)r.GetType().GetMethod("fetch_data",hidden).Invoke(r,null),"Reservation values");
                    Call(r,"add_update",0,"insert");
                    Call(r,"load_data");
                    Assert(((ListView)r.Controls.Find("lvDisplay",true)[0]).Items.Count==2,"New reservation");
                    Call(main.Controls.Find("uC_Order1",true)[0],"RefreshChoices");
                    Assert(((ComboBox)main.Controls.Find("cboMenu",true)[0]).Items.Count==14,"New menu selectable");
                }
                cmd.CommandText="INSERT INTO orders(CustomerID) VALUES(1); SELECT last_insert_rowid();";
                int id=Convert.ToInt32(cmd.ExecuteScalar());
                Assert(Change(id,4,2,false)==8000m && Change(id,7,1,false)==13000m,"Add items");
                Assert(Change(id,4,0,true)==5000m && Change(id,7,0,true)==0m,"Remove items");
                cmd.CommandText="INSERT INTO MenuItems(Name,Price) VALUES('Test',3.15); SELECT last_insert_rowid();";
                int menu=Convert.ToInt32(cmd.ExecuteScalar());
                Assert(Change(id,menu,2,false)==6.30m,"Fractional price");
                cmd.CommandText="DELETE FROM orders WHERE OrderID="+id;
                cmd.ExecuteNonQuery();
                cmd.CommandText="SELECT COUNT(*) FROM OrderDetails WHERE OrderID="+id;
                Assert(Convert.ToInt32(cmd.ExecuteScalar())==0,"Cancel order");
            }
            return 0;
        }
        catch(Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
