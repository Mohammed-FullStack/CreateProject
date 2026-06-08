using System.Web;
using System.Web.Optimization;

namespace Facturacion
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/js").Include(
               "~/Scripts/jquery-3.3.1.js",
               "~/Scripts/bootstrap.min.js",
               "~/Scripts/js/jquery.min.js",    
               "~/Scripts/js/bootstrap.bundle.min.js",
               "~/Scripts/js/sweetalert2@8.js",
               "~/Scripts/js/DataTable/jquery.dataTables.min.js",
               "~/Scripts/js/DataTable/dataTables.bootstrap4.min.js",
               "~/Scripts/js/bootstrap-datepicker.min.js",
               "~/Scripts/js/Commun.js",
               "~/Scripts/js/appfunctions.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                      ));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                    ));

            bundles.Add(new StyleBundle("~/Content/css").Include(

                    "~/Content/fontawesome/css/all.min.css",
                    "~/Content/sb-admin.min.css",
                    "~/Content/dataTables.bootstrap4.min.css",
                    "~/Content/bootstrap-datepicker3.standalone.min.css",
                    "~/Content/estilosdelproyecto.css"));
        }
    }
}
