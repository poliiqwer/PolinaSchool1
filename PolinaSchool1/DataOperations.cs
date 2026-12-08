using System.Data;
using System.Data.SqlClient;

namespace PolinaSchool1
{
    internal class DataOperations
    {
        SqlConnection _con = new SqlConnection("TrustServerCertificate=True;" +
               "Integrated Security=True;" +
               "Persist Security Info=False;" +
               "User ID=25300730;" +
               "Initial Catalog=PolinaSchool;" +
               "Data Source=PLABSQLW19S1,49172");
        SqlDataAdapter _adapter;
        DataTable _dt = new DataTable();
       
        private void GenerationCommand(string SelectCommand)
        {
             _adapter = new SqlDataAdapter(SelectCommand, _con); 
            var _dt = new DataTable();
            if (_con.State != ConnectionState.Open)
                 _con .Open();
            SqlCommandBuilder _cmdbilder = new SqlCommandBuilder (_adapter);
            _adapter.DeleteCommand = _cmdbilder.GetDeleteCommand(true);
            _adapter.InsertCommand = _cmdbilder.GetInsertCommand(true);
            _adapter.UpdateCommand = _cmdbilder.GetUpdateCommand(true);

        }
        public DataTable GetData( string SelectCommand)
        {
            GenerationCommand (SelectCommand);
            _dt = new DataTable();
            _adapter.Fill(_dt);
            return _dt;
        }
        public int SaveAll()
        {
            var affectedrows = _adapter.Update(_dt);
                return affectedrows;
        }
    }
}
