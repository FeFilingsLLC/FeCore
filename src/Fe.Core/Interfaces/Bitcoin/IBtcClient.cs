using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Interfaces.Bitcoin
{
    /// <summary>
    /// Provides an client interface with 
    ///  a server running a bitcoin core node
    /// </summary>
    public interface IBtcClient
    {
        #region Properties

        #endregion

        #region Methods
        string GetCurrentBlockHeader(uint nonce);
        ulong GetBlockHeight();
        #endregion
    }
}
