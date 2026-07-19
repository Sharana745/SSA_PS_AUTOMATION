using System.IO;

namespace SSA_01_PS_Kinematics.Models
{
    public class JobInfo
    {
        public string JobFile;
        public string CojtPath;
        public string ComponentType;

        public string Name
        {
            get { return Path.GetFileNameWithoutExtension(JobFile); }
        }
    }
}