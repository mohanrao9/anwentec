using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Anwentec.Plugins.MSCRM
{
    public class validateName : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
           
            IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            ITracingService tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
            IOrganizationServiceFactory serviceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            IOrganizationService service = serviceFactory.CreateOrganizationService(context.UserId);

            try
            {
                if (context.InputParameters.Contains("Target") && context.InputParameters["Target"] is Entity contact)
                {
                    tracingService.Trace("Plugin exucution started...");

                    // Check if it's a Contact entity
                    if (contact.LogicalName != "contact")
                        return;

                    // Check if lastname attribute exists
                    if (contact.Contains("lastname") && contact["lastname"] != null)
                    {
                        string lastName = contact["lastname"].ToString().Trim();
                        tracingService.Trace($"Validating last name: {lastName}");

                        // Regex to allow only alphabets and spaces
                        Regex regex = new Regex(@"^[A-Za-z\s'\.\-,@#&]+$");

                        // If it contains special characters or numbers, throw error
                        if (!regex.IsMatch(lastName))
                        {
                            throw new InvalidPluginExecutionException("Last Name can only contain letters and spaces.");
                        }

                        tracingService.Trace("Last name validation passed successfully.");
                    }
                    else
                    {
                        tracingService.Trace("No last name found, skipping validation.");
                    }
                }
            }

            catch (Exception ex)
            {
                tracingService.Trace("Error occured: {0}" , ex.ToString());
                throw;
            }
        }
    }
}
