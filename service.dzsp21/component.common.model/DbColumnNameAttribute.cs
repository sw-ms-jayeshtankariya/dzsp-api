namespace component.common.model
{
    [System.AttributeUsage(System.AttributeTargets.Property)]
    public class DbColumnName : System.Attribute
    {
        public string ColumnName { get { return _columnName; } }
        private string _columnName;
        public DbColumnName(string ColumnName)
        {
            _columnName = ColumnName;
        }
    }
}
