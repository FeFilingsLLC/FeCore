using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fe.EC2Manager.Interfaces
{
    public interface IEC2Manager
    {
        #region Properties
        IEnumerable<IEC2Instance> Instances { get; }
        #endregion

        #region Methods
        bool KillInstance(string id);
        bool KillInstance(IEC2Instance instance);
        bool StartInstance(string id);
        bool StartInstance(IEC2Instance instance);
        #endregion
    }
}
