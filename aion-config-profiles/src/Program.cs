using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("Aion Config Profiles")]
[assembly: AssemblyProduct("Aion Config Profiles")]
[assembly: AssemblyVersion("2.0.0.0")]

namespace AionCfgManager
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AionCfgManager");
            try { Application.Run(new ProfilesForm(new Store(root, new AclLocker()))); }
            catch (Exception ex) { MessageBox.Show("The app could not start.\n\n" + ex.Message, "Aion Config Profiles"); }
        }
    }
}
