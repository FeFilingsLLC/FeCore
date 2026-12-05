using Fe.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fe.Core.Serialization
{
    public abstract class SerializableBase : IdentifiableBase, ISerializable
    {
        #region Properties
        public string SerializedOutput
        {
            get
            {
                try
                {
                    if (!_getSerializedOutput(out string output))
                        throw new Exception("Falure returned from abstract implementation");

                    return output;
                }
                catch (Exception exc)
                {
                    Logging.Error($"Failure to produce serialized output: {exc.Message}\n{exc.StackTrace}");
                }

                return "";
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Deserialize input into this
        ///  instance
        /// </summary>
        public bool Deserialize(string input)
        {
            try
            {
                return _deserialize(input);
            }
            catch (Exception exc)
            {
                Logging.Error($"Failure to deserialize: {exc.Message}\n{exc.StackTrace}");
            }

            return false;
        }

        #region Abstract
        protected abstract bool _getSerializedOutput(out string output);
        protected abstract bool _deserialize(string input);
        #endregion

        #endregion
    }

}
