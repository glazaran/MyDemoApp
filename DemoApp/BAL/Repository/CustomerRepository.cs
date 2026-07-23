using DemoApp.BAL.Models;
using DemoApp.BAL.Repository;
using DemoApp.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Contexts;

public class CustomerRepository : Repository
{
    public CustomerModel GetById(Guid Id)
    {
        return Context.Customers
                .Where(x => x.Id == Id)
                .Select(x => new CustomerModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Address = x.Address,
                    CustomerType = x.CustomerType.Description,
                    CustomerTypeId = x.CustomerTypeId,
                    Activities = x.Activities.Select(y => new ActivityModel
                    {
                        Id = y.Id,
                        StartDate = y.StartDate,
                        EndDate = y.EndDate,
                        ActivityTypeId = y.ActivityTypeId,
                        Description = y.Description
                    }).ToList()
                })
                .FirstOrDefault();
    }
    public List<CustomerModel> GetByCriteria(CustomerCriteria criteria)
    {
        var query = Context.Customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(criteria.Name))
        {
            query = query.Where(x => x.Name.Contains(criteria.Name));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Address))
        {
            query = query.Where(x => x.Address.Contains(criteria.Address));
        }

        if (criteria.CustomerTypeId != null)
        {
            query = query.Where(x => x.CustomerTypeId == criteria.CustomerTypeId);
        }

        return query
               .Select(x => new CustomerModel
               {
                   Id = x.Id,
                   Name = x.Name,
                   Address = x.Address,
                   CustomerType = x.CustomerType.Description,
                   CustomerTypeId = x.CustomerTypeId,
                   Activities = x.Activities.Select(y => new ActivityModel
                   {
                       Id = y.Id,
                       StartDate = y.StartDate,
                       EndDate = y.EndDate,
                       ActivityTypeId = y.ActivityTypeId,
                       Description = y.Description
                   }).ToList()

               })
               .OrderBy(x => x.Name)
               .ToList();
    }


    public void Save(CustomerModel Customer, List<ActivityModel> DeletedActivities)
    {
        if (Customer.Id == null || Customer.Id.Value == Guid.Empty)
        {
            Add(Customer);
        }
        else
        {
            Update(Customer);
        }

        foreach (var item in DeletedActivities) //Delete Activities from existing Customer
        {
            if (item.Id != null)
            {
                var DeleteRecord = Context.Activities.FirstOrDefault(x => x.Id == item.Id);
                if (DeleteRecord != null)
                {
                    Context.Activities.Remove(DeleteRecord);
                }
            }
        }
        SaveChanges();
    }
    public ActionResult TrySave(CustomerModel Customer, List<ActivityModel> DeletedActivities)
    {
        try
        {
            Save(Customer, DeletedActivities);
            return new ActionResult { Success = true };
        }
        catch (Exception ex)
        {
            return new ActionResult { Success = false, Error = ex.Message };
        }
    }


    private void Add(CustomerModel record)
    {
        var CustomerEntity = Context.Customers.Create();
        CustomerEntity.Name = record.Name;
        CustomerEntity.Address = record.Address;
        CustomerEntity.CustomerTypeId = record.CustomerTypeId;
        Context.Customers.Add(CustomerEntity);

        foreach (var item in record.Activities)
        {
            var activity = new Activity
            {
                ActivityTypeId = item.ActivityTypeId,
                Description = item.Description,
                StartDate = item.StartDate,
                EndDate = item.EndDate
            };
            CustomerEntity.Activities.Add(activity);
        }
    }
    public void Delete(CustomerModel record)
    {
        if (record.Id != null)
        {
            var CustomerEntity = Context.Customers.FirstOrDefault(c => c.Id == record.Id);
            if (CustomerEntity != null)
            {
                Context.Activities.RemoveRange(CustomerEntity.Activities);
                Context.Customers.Remove(CustomerEntity);
            }
            SaveChanges();
        }
    }
    private void Update(CustomerModel record)
    {
        var CustomerEntity = Context.Customers.Find(record.Id.Value);
        CustomerEntity.Name = record.Name;
        CustomerEntity.Address = record.Address;
        CustomerEntity.CustomerTypeId = record.CustomerTypeId;

        foreach (var item in record.Activities)
        {
            if (item.Id == null) //adding new activity for existing customer
            {
                var ActivityEntity = new Activity
                {
                    ActivityTypeId = item.ActivityTypeId,
                    Description = item.Description,
                    StartDate = item.StartDate,
                    EndDate = item.EndDate,
                };
                CustomerEntity.Activities.Add(ActivityEntity);
            }
            else  //update attributes for existing activity of existing customer
            {
                var EntityToUpdate = Context.Activities.Find(item.Id.Value);
                EntityToUpdate.Description = item.Description;
                EntityToUpdate.StartDate = item.StartDate;
                EntityToUpdate.EndDate = item.EndDate;
                EntityToUpdate.ActivityTypeId = item.ActivityTypeId;
            }
        }
    }
}
