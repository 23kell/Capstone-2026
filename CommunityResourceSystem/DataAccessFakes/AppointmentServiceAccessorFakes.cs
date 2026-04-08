using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessInterfaces;
using DataDomain;

namespace DataAccessFakes
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-16
    /// Summary: Holds Fake Data about AppointmentServices
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-03-23
    /// What Was Changed: Added implementation for SelectAppointmentServicePaginated
    /// </summary>
    public class AppointmentServiceAccessorFakes : IAppointmentServiceAccessor
    {
        List<AppointmentServiceVM> _appointmentServices;

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Initialize private variables and fills them with sample data
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Inital Creation
        /// </summary>
        public AppointmentServiceAccessorFakes()
        {
            _appointmentServices = new List<AppointmentServiceVM>();
            _appointmentServices.Add(new AppointmentServiceVM()
            {
                AppointmentSlotID = 1,
                ProviderID = "Provider 1",
                ServiceName = "Service for Appointment Service 1",
                ServiceDescription = "Fake appointment 1",
                SlotDate = DateOnly.Parse("2026-03-24"),
                SlotTime = TimeOnly.Parse("7:42"),
                DurationMinutes = 30,
                ServiceType = "Service Type 1",
                Capacity = 1,
                BookedCount = 0,
                Status = "Available",
                StreetAddress = "213 Street Address",
                City = "Cedar Rapids",
                State = "State",
                ZipCode = "08641",
                Phone = "(123) 456-7890",
                Email = "John@company.com",
                Website = "www.John@website.com",
                ServiceSpecialties = "Law",
                Requirements = "none",
                BeforeInstructions = "Before Instuctions",
                DuringInstructions = "Appointment happens",
                AfterInstructions = "Everything is better",
                OnlineBooking = true,
                PhoneCheckIn = true,
                OnlineQueueSystem = true,
                AdvanceNotice = "24-48 hours preferred",
                SpecialRequirements = "none",
                DeactivationReason = null,
                DeactivationNotes = null,
                DeactivationTiming = null,
                Active = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                DeactivatedAt = null,
            });
            _appointmentServices.Add(new AppointmentServiceVM()
            {
                AppointmentSlotID = 2,
                ProviderID = "Provider 1",
                ServiceName = "Service for Appointment Service 2",
                ServiceDescription = "Fake appointment 2",
                SlotDate = DateOnly.Parse("2026-02-16"),
                SlotTime = TimeOnly.Parse("7:50"),
                DurationMinutes = 30,
                ServiceType = "Service Type 1",
                Capacity = 1,
                BookedCount = 0,
                Status = "Available",
                StreetAddress = "213 Street Address",
                City = "Cedar Rapids",
                State = "State",
                ZipCode = "08641",
                Phone = "(123) 456-7890",
                Email = "John@company.com",
                Website = "www.John@website.com",
                ServiceSpecialties = "Law",
                Requirements = "none",
                BeforeInstructions = "Before Instuctions",
                DuringInstructions = "Appointment happens",
                AfterInstructions = "Everything is better",
                OnlineBooking = true,
                PhoneCheckIn = true,
                OnlineQueueSystem = false,
                AdvanceNotice = "24-48 hours preferred",
                SpecialRequirements = "none",
                DeactivationReason = null,
                DeactivationNotes = null,
                DeactivationTiming = null,
                Active = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                DeactivatedAt = null,
            });
            _appointmentServices.Add(new AppointmentServiceVM()
            {
                AppointmentSlotID = 3,
                ProviderID = "Provider 1",
                ServiceName = "Service for Appointment Service 3",
                ServiceDescription = "Fake appointment 3",
                SlotDate = DateOnly.Parse("2026-02-16"),
                SlotTime = TimeOnly.Parse("7:50"),
                DurationMinutes = 30,
                ServiceType = "Service Type 2",
                Capacity = 1,
                BookedCount = 0,
                Status = "Available",
                StreetAddress = "213 Street Address",
                City = "Cedar Rapids",
                State = "IA",
                ZipCode = "08641",
                Phone = "(123) 456-7890",
                Email = "John@company.com",
                Website = "www.John@website.com",
                ServiceSpecialties = "Law",
                Requirements = "none",
                BeforeInstructions = "Before Instuctions",
                DuringInstructions = "Appointment happens",
                AfterInstructions = "Everything is better",
                OnlineBooking = true,
                PhoneCheckIn = false,
                OnlineQueueSystem = true,
                AdvanceNotice = "24-48 hours preferred",
                SpecialRequirements = "none",
                DeactivationReason = null,
                DeactivationNotes = null,
                DeactivationTiming = null,
                Active = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                DeactivatedAt = null,
            });
            _appointmentServices.Add(new AppointmentServiceVM()
            {
                AppointmentSlotID = 4,
                ProviderID = "Provider 1",
                ServiceName = "Service for Appointment Service 1",
                ServiceDescription = "Fake appointment 4",
                SlotDate = DateOnly.Parse("2026-02-16"),
                SlotTime = TimeOnly.Parse("7:50"),
                DurationMinutes = 30,
                ServiceType = "Service Type 2",
                Capacity = 1,
                BookedCount = 0,
                Status = "Booked",
                StreetAddress = "213 Street Address",
                City = "Cedar Rapids",
                State = "IA",
                ZipCode = "08641",
                Phone = "(123) 456-7890",
                Email = "John@company.com",
                Website = "www.John@website.com",
                ServiceSpecialties = "Law",
                Requirements = "none",
                BeforeInstructions = "Before Instuctions",
                DuringInstructions = "Appointment happens",
                AfterInstructions = "Everything is better",
                OnlineBooking = false,
                PhoneCheckIn = true,
                OnlineQueueSystem = true,
                AdvanceNotice = "24-48 hours preferred",
                SpecialRequirements = "none",
                DeactivationReason = null,
                DeactivationNotes = null,
                DeactivationTiming = null,
                Active = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                DeactivatedAt = null,
            });
            _appointmentServices.Add(new AppointmentServiceVM()
            {
                AppointmentSlotID = 5,
                ProviderID = "Provider 2",
                ServiceName = "Service for Appointment Service 1",
                ServiceDescription = "Fake appointment 5",
                SlotDate = DateOnly.Parse("2026-03-16"),
                SlotTime = TimeOnly.Parse("7:50"),
                DurationMinutes = 30,
                ServiceType = "Service Type 1",
                Capacity = 1,
                BookedCount = 0,
                Status = "Full",
                StreetAddress = "213 Street Address",
                City = "Cedar Rapids",
                State = "IA",
                ZipCode = "08641",
                Phone = "(123) 456-7890",
                Email = "John@company.com",
                Website = "www.John@website.com",
                ServiceSpecialties = "Law",
                Requirements = "none",
                BeforeInstructions = "Before Instuctions",
                DuringInstructions = "Appointment happens",
                AfterInstructions = "Everything is better",
                OnlineBooking = false,
                PhoneCheckIn = false,
                OnlineQueueSystem = true,
                AdvanceNotice = "none",
                SpecialRequirements = null,
                DeactivationReason = null,
                DeactivationNotes = null,
                DeactivationTiming = null,
                Active = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                DeactivatedAt = null,
            });
            _appointmentServices.Add(new AppointmentServiceVM()
            {
                AppointmentSlotID = 6,
                ProviderID = "Provider 2",
                ServiceName = "Service for Appointment Service 3",
                ServiceDescription = "Fake appointment 5",
                SlotDate = DateOnly.Parse("2026-04-16"),
                SlotTime = TimeOnly.Parse("7:50"),
                DurationMinutes = 30,
                ServiceType = "Service Type 1",
                Capacity = 1,
                BookedCount = 0,
                Status = "Available",
                StreetAddress = "213 Street Address",
                City = "Cedar Rapids",
                State = "IA",
                ZipCode = "08641",
                Phone = "(123) 456-7890",
                Email = "John@company.com",
                Website = "www.John@website.com",
                ServiceSpecialties = "Law",
                Requirements = "none",
                BeforeInstructions = "Before Instuctions",
                DuringInstructions = "Appointment happens",
                AfterInstructions = "Everything is better",
                OnlineBooking = true,
                PhoneCheckIn = false,
                OnlineQueueSystem = false,
                AdvanceNotice = "none",
                SpecialRequirements = null,
                DeactivationReason = "Not Needed",
                DeactivationNotes = "I don't need this appointmnet anymore",
                DeactivationTiming = "Immediate",
                Active = false,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                DeactivatedAt = DateTime.Now,
            });
            _appointmentServices.Add(new AppointmentServiceVM()
            {
                AppointmentSlotID = 7,
                ProviderID = "Provider 2",
                ServiceName = "Service for Appointment Service 3",
                ServiceDescription = "Fake appointment 5",
                SlotDate = DateOnly.Parse("2026-04-16"),
                SlotTime = TimeOnly.Parse("7:50"),
                DurationMinutes = 30,
                ServiceType = "Service Type 1",
                Capacity = 1,
                BookedCount = 0,
                Status = "Available",
                StreetAddress = "213 Street Address",
                City = "Cedar Rapids",
                State = "IA",
                ZipCode = "08641",
                Phone = "(123) 456-7890",
                Email = "John@company.com",
                Website = "www.John@website.com",
                ServiceSpecialties = "Law",
                Requirements = "none",
                BeforeInstructions = "Before Instuctions",
                DuringInstructions = "Appointment happens",
                AfterInstructions = "Everything is better",
                OnlineBooking = true,
                PhoneCheckIn = false,
                OnlineQueueSystem = false,
                AdvanceNotice = "none",
                SpecialRequirements = null,
                DeactivationReason = null,
                DeactivationNotes = null,
                DeactivationTiming = null,
                Active = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                DeactivatedAt = null,
            });
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Returns an AppointmentService with a matching ID from the fake data
        ///          Returns a null AppointmentService if none is found
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Inital Creation
        /// </summary>
        public AppointmentService SelectAppointmentServiceByID(int appointmentSlotID)
        {
            AppointmentService appointmentService = null;

            foreach (AppointmentService service in _appointmentServices)
            {
                if (service.AppointmentSlotID == appointmentSlotID)
                {
                    appointmentService = service;
                    break;
                }
            }

            return appointmentService;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-18
        /// Summary: Returns a List of AppointmentService that are active
        ///          have not passed and have the same serviceType
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-18
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<AppointmentServiceVM> SelectRelatedAppointmentServices(int appointmentSlotID, string serviceType)
        {
            List<AppointmentServiceVM> results = new List<AppointmentServiceVM>();

            foreach (AppointmentServiceVM service in _appointmentServices)
            {
                if (results.Count == 3)
                {
                    break;
                }

                if (service.Status == "Available" &&
                    service.ServiceType == serviceType &&
                    service.AppointmentSlotID != appointmentSlotID &&
                    service.Active &&
                    service.SlotDate >= DateOnly.Parse("2026-02-19"))
                { 
                    results.Add(service);
                }
            }

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Returns a PaginatedResults list of ApppointmentServiceVMs
        ///          where the providerID match and the status match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Inital Creation
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> SelectAppointmentServiceByProviderPaginated(string providerID, string status = "All", string serviceType = "All", int pageNumber = 1, int pageSize = 20)
        {
            PaginatedResult<AppointmentServiceVM> results = new PaginatedResult<AppointmentServiceVM>();

            if (status == "All" && serviceType == "All")
            {
                results.Item = _appointmentServices.Where(app => app.ProviderID == providerID).ToList();
            }
            else if (status != "All" && serviceType == "All")
            {
                results.Item = _appointmentServices.Where(app => app.ProviderID == providerID &&
                                                                   app.Status == status).ToList();
            }
            else if (status == "All" && serviceType != "All")
            {
                results.Item = _appointmentServices.Where(app => app.ProviderID == providerID &&
                                                                   app.ServiceType == serviceType).ToList();
            }
            else
            {
                results.Item = _appointmentServices.Where(app => app.ProviderID == providerID &&
                                                                   app.Status == status &&
                                                                   app.ServiceType == serviceType).ToList();
            }

            results.TotalCount = results.Item.Count;
            results.PageNumber = pageNumber;
            results.PageSize = pageSize;
            results.TotalPages = (int)Math.Ceiling((double)results.TotalCount / pageSize);

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-23
        /// Summary: Returns a PaginatedResults list of ApppointmentServiceVMs
        ///          of all providers
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-23
        /// What Was Changed: Initial Creation
        /// </summary>
        public PaginatedResult<AppointmentServiceVM> SelectAppointmentServicePaginated(string status = "All", string serviceType = "All", int pageNumber = 1, int pageSize = 20)
        {
            PaginatedResult<AppointmentServiceVM> results = new PaginatedResult<AppointmentServiceVM>();

            if (status == "All" && serviceType == "All")
            {
                results.Item = _appointmentServices.ToList();
            }
            else if (status != "All" && serviceType == "All")
            {
                results.Item = _appointmentServices.Where(app => app.Status == status).ToList();
            }
            else if (status == "All" && serviceType != "All")
            {
                results.Item = _appointmentServices.Where(app => app.ServiceType == serviceType).ToList();
            }
            else
            {
                results.Item = _appointmentServices.Where(app => app.Status == status &&
                                                                 app.ServiceType == serviceType).ToList();
            }

            results.TotalCount = results.Item.Count;
            results.PageNumber = pageNumber;
            results.PageSize = pageSize;
            results.TotalPages = (int)Math.Ceiling((double)results.TotalCount / pageSize);

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Selects distinct ServiceTypes connected to the providerID
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> SelectServiceTypesByProviderID(string providerID)
        {
            List<string> results;

            results = _appointmentServices.Where(app => app.ProviderID == providerID)
                                            .Select(app => app.ServiceType)
                                            .Distinct()
                                            .ToList();

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-16
        /// Summary: Selects distinct Statuses within the whole set of fakes
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-16
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> SelectStatuses()
        {
            List<string> results;

            results = _appointmentServices.Select(app => app.Status)
                                            .Distinct()
                                            .ToList();

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-26
        /// Summary: Selects distinct ServiceTypes
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-26
        /// What Was Changed: Inital Creation
        /// </summary>
        public List<string> SelectAppointmentServiceTypes()
        {
            List<string> results = new List<string> ();

            results = _appointmentServices.Select(app => app.ServiceType).Distinct().ToList();

            return results;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-27
        /// Summary: Inserts a new AppointmentService into 
        ///          _appointmentServiceVMs
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-27
        /// What Was Changed: Inital Creation
        /// </summary>
        public int InsertAppointmentService(AppointmentService appointmentService)
        {
            int newID = 0;
            string[] validProviderIDs = { "Provider 1", "Provider 2", "Provider 3" };

            if (!validProviderIDs.Contains(appointmentService.ProviderID))
            {
                throw new Exception("ProviderID is invalid");
            }

            _appointmentServices.Add(ConvertToVM(appointmentService));
            newID = _appointmentServices.Count;

            return newID;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-03
        /// Summary: Updates an existing Appointment Service from the _appointmentServices list
        ///          where the AppointmentSlotID, ServiceName, ServiceType,SlotDate, SlotTime match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-03
        /// What Was Changed: Initial Creation
        /// </summary>
        public int UpdateAppointmentService(AppointmentService newAppointmentService, AppointmentService oldAppointmentService)
        {
            int rowCount = 0;

            for(int i = 0; i < _appointmentServices.Count; i++)
            {
                AppointmentService service = _appointmentServices[i];

                if (service.AppointmentSlotID.Equals(oldAppointmentService.AppointmentSlotID) &&
                   service.ProviderID.Equals(oldAppointmentService.ProviderID) &&
                   service.ServiceName.Equals(oldAppointmentService.ServiceName) &&
                   service.ServiceType.Equals(oldAppointmentService.ServiceType) &&
                   service.SlotDate.Equals(oldAppointmentService.SlotDate) &&
                   service.SlotTime.Equals(oldAppointmentService.SlotTime))
                {
                    _appointmentServices[i] = ConvertToVM(newAppointmentService);
                    rowCount++;
                    break;
                }
            }

            return rowCount;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-04
        /// Summary: Deactivate the service from the _appointmentService list
        ///          where the AppointmentSlotIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-04
        /// What Was Changed: Initial Creation
        /// </summary>
        public int DeactivateAppointmentService(int appointmentSlotID, string reason, string? notes = null, string timing = "Immediate")
        {
            int rowCount = 0;

            for (int i = 0; i < _appointmentServices.Count; i++)
            {
                AppointmentService service = _appointmentServices[i];
                if (service.AppointmentSlotID.Equals(appointmentSlotID) &&
                    service.Active == true)
                {
                    _appointmentServices[i].Active = false;
                    _appointmentServices[i].Status = "Inactive";
                    _appointmentServices[i].DeactivationReason = reason;
                    _appointmentServices[i].DeactivationNotes = notes;
                    _appointmentServices[i].DeactivationTiming = timing;
                    _appointmentServices[i].DeactivatedAt = DateTime.Now;
                    rowCount++;
                    break;
                }
            }

            return rowCount;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-03-04
        /// Summary: Reactivate the service from the _appointmentService list
        ///          where the AppointmentSlotIDs match
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-03-04
        /// What Was Changed: Initial Creation
        /// </summary>
        public int ReactivateAppointmentService(int appointmentSlotID)
        {
            int rowCount = 0;

            for (int i = 0; i < _appointmentServices.Count; i++)
            {
                AppointmentService service = _appointmentServices[i];
                if (service.AppointmentSlotID.Equals(appointmentSlotID) &&
                    service.Active == false)
                {
                    _appointmentServices[i].Active = true;
                    _appointmentServices[i].Status = "Active";
                    _appointmentServices[i].DeactivationReason = null;
                    _appointmentServices[i].DeactivationNotes = null;
                    _appointmentServices[i].DeactivationTiming = null;
                    _appointmentServices[i].DeactivatedAt = DateTime.Now;
                    rowCount++;
                    break;
                }
            }

            return rowCount;
        }

        /// <summary>
        /// Creator: Hunter Jordan
        /// Created: 2026-02-27
        /// Summary: Sets all properties from an AppointmentService and 
        ///          sets them equal to the properties in the AppointmentServiceVM then returns it
        /// Last Updated By: Hunter Jordan
        /// Last Updated: 2026-02-27
        /// What Was Changed: Initial Creation
        /// </summary>
        private AppointmentServiceVM ConvertToVM(AppointmentService appointmentService)
        {
            AppointmentServiceVM result = new AppointmentServiceVM()
            {

                AppointmentSlotID = appointmentService.AppointmentSlotID,
                ProviderID = appointmentService.ProviderID,
                ServiceName = appointmentService.ServiceName,
                ServiceDescription = appointmentService.ServiceDescription,
                SlotDate = appointmentService.SlotDate,
                SlotTime = appointmentService.SlotTime,
                DurationMinutes = appointmentService.DurationMinutes,
                ServiceType = appointmentService.ServiceType,
                Capacity = appointmentService.Capacity,
                BookedCount = appointmentService.BookedCount,
                Status = appointmentService.Status,
                StreetAddress = appointmentService.StreetAddress,
                City = appointmentService.City,
                State = appointmentService.State,
                ZipCode = appointmentService.ZipCode,
                Phone = appointmentService.Phone,
                Email = appointmentService.Email,
                Website = appointmentService.Website,
                ServiceSpecialties = appointmentService.ServiceSpecialties,
                Requirements = appointmentService.Requirements,
                BeforeInstructions = appointmentService.BeforeInstructions,
                DuringInstructions = appointmentService.DuringInstructions,
                AfterInstructions = appointmentService.AfterInstructions,
                OnlineBooking = appointmentService.OnlineBooking,
                PhoneCheckIn = appointmentService.PhoneCheckIn,
                OnlineQueueSystem = appointmentService.OnlineQueueSystem,
                AdvanceNotice = appointmentService.AdvanceNotice,
                SpecialRequirements = appointmentService.SpecialRequirements,
                DeactivationReason = appointmentService.DeactivationReason,
                DeactivationNotes = appointmentService.DeactivationNotes,
                DeactivationTiming = appointmentService.DeactivationTiming,
                Active = appointmentService.Active,
                CreatedAt = appointmentService.CreatedAt,
                UpdatedAt = appointmentService.UpdatedAt,
                DeactivatedAt = appointmentService.DeactivatedAt,
            };

            return result;
        }
    }
}
