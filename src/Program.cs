using System;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace Pet_Cafe
{
    internal static class Program
    {
        internal static readonly bool Installed = File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "installed.flag"));
        internal static readonly string DataDirectory = Installed
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PetCafe", "Data")
            : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        internal static readonly string ConnectionString = new SQLiteConnectionStringBuilder
        {
            DataSource = Path.Combine(DataDirectory, "pet_cafe.db"), ForeignKeys = true, DefaultTimeout = 5
        }.ConnectionString;

        internal static void InitializeDatabase()
        {
            Directory.CreateDirectory(DataDirectory);
            using (var db = new SQLiteConnection(ConnectionString))
            {
                db.Open();
                using (var tx = db.BeginTransaction())
                using (var cmd = new SQLiteCommand("PRAGMA user_version", db, tx))
                {
                    int version = Convert.ToInt32(cmd.ExecuteScalar());
                    if (version == 0)
                    {
                        using (var reader = new StreamReader(typeof(Program).Assembly.GetManifestResourceStream("Schema.sql")))
                            cmd.CommandText = reader.ReadToEnd();
                        cmd.ExecuteNonQuery();
                    }
                    else if (version != 1) throw new InvalidDataException("Unsupported database version.");
                    tx.Commit();
                }
            }
        }

        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                InitializeDatabase();
                Application.Run(new frm_Welcome());
            }
            catch (Exception error)
            {
                MessageBox.Show("Pet Cafe could not start. Check that the data folder is writable.\n\n"
                    + DataDirectory + "\n" + error.Message, "Pet Cafe", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
