using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace BaseDatos.BusinessLogic.Excepciones
 
{
    /// <summary>
    /// Representación de que no se ha cumplido la validación de una entidad
    /// </summary>
    public class ValidationException : ApplicationException
    {

        public string TypeObject { get; private set; }

        private IDictionary<String, String> messages = new Dictionary<string, string>();

        public ValidationException(string typeObject)
        {
            this.TypeObject = typeObject;
        }

        public void AddMessage(string field, string messageValidation)
        {
            this.messages[field] = messageValidation;
        }

        public int NumberMessages
        {
            get
            {
                return this.messages.Count;
            }
        }

        public IDictionary<string, string> GetMessages()
        {
            return messages;
        }

        public void ThrowIfErrors()
        {
            if (NumberMessages > 0)
                throw this;
        }

        public void AddModelError(ModelStateDictionary modelState)
        {
            foreach (var par in this.messages)
            {
                if (modelState.ContainsKey(par.Key))
                    modelState.Remove(par.Key);
                modelState.AddModelError(par.Key, par.Value);
            }
        }

    }
}

