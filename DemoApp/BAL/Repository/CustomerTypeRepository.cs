using DemoApp.BAL.Models;
using DemoApp.BAL.Repository;
using DemoApp.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Contexts;

public class CustomerTypeRepository : Repository
{
    public List<CustomerTypeModel> GetCustomerTypes()
    {
        return Context.CustomerTypes
            .Select(v =>
                new CustomerTypeModel
                {
                    Id = v.Id,
                    Description = v.Description
                })
            .OrderBy(e => e.Description)
            .ToList();
    }

    public void Save(List<CustomerTypeModel> CustomerTypeRecords, List<CustomerTypeModel> DeletedCustomerTypes)
    {
        foreach (var item in CustomerTypeRecords)
        {
            if (item.Id == null || item.Id.Value == Guid.Empty)
                Add(item);
            else
                Update(item);
        }

        foreach (var item in DeletedCustomerTypes)
        {
            Delete(item);
        }
        SaveChanges();
    }
    public ActionResult TrySave(List<CustomerTypeModel> CustomerTypeRecords, List<CustomerTypeModel> DeletedCustomerTypes)
    {
        try
        {
            Save(CustomerTypeRecords, DeletedCustomerTypes);
            return new ActionResult { Success = true };
        }
        catch (Exception ex)
        {
            return new ActionResult { Success = false, Error = ex.Message };
        }
    }

    private void Add(CustomerTypeModel record)
    {
        var CustomerTypeEntity = new CustomerType
        {
            Description = record.Description
        };

        Context.CustomerTypes.Add(CustomerTypeEntity);
    }
    private void Delete(CustomerTypeModel record)
    {
        if (record.Id != null)
        {
            var CustomerTypeEntity = Context.CustomerTypes.FirstOrDefault(c => c.Id == record.Id);
            if (CustomerTypeEntity != null)
            {
                Context.CustomerTypes.Remove(CustomerTypeEntity);
            }
        }
    }
    private void Update(CustomerTypeModel record)
    {
        var CustomerTypeEntity = Context.CustomerTypes.Find(record.Id.Value);
        CustomerTypeEntity.Description = record.Description;
    }
}