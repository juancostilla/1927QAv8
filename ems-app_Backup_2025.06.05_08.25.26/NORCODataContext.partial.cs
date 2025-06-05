namespace ems_app
{
    public partial class NORCODataContext
    {
        public NORCODataContext() :
        base(global::System.Configuration.ConfigurationManager.ConnectionStrings["NORCOConnectionString"].ConnectionString, mappingSource)
        {
            OnCreated();
        }
    }
}