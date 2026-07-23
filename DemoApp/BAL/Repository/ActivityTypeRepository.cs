using DemoApp.BAL.Models;
using DemoApp.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Contexts;

public List<ActivityTypeModel> GetActivityTypes()
{
    return Context.ActivityTypes
        .Select(x =>
            new ActivityTypeModel
            {
                Id = x.Id,
                Description = x.Description
            })
        .OrderBy(x => x.Description)
        .ToList();
}

public void Save(List<ActivityTypeModel> ActivityTypeRecords, List<ActivityTypeModel> DeletedActivityTypes)
{
    foreach (var item in ActivityTypeRecords)
    {
        if (item.Id == null || item.Id.Value == Guid.Empty)
            Add(item);
        else
            Update(item);
    }

    foreach (var item in DeletedActivityTypes)
    {
        Delete(item);
    }
    SaveChanges();
}
public ActionResult TrySave(List<ActivityTypeModel> ActivityTypeRecords, List<ActivityTypeModel> DeletedActivityTypes)
{
    try
    {
        Save(ActivityTypeRecords, DeletedActivityTypes);
        return new ActionResult { Success = true };
    }
    catch (Exception ex)
    {
        return new ActionResult { Success = false, Error = ex.Message };
    }
}

private void Add(ActivityTypeModel record)
{
    var ActivityTypeEntity = new ActivityType
    {
        Description = record.Description
    };

    Context.ActivityTypes.Add(ActivityTypeEntity);
}
private void Delete(ActivityTypeModel record)
{
    if (record.Id != null)
    {
        var ActivityTypeEntity = Context.ActivityTypes.FirstOrDefault(c => c.Id == record.Id);
        if (ActivityTypeEntity != null)
        {
            Context.ActivityTypes.Remove(ActivityTypeEntity);
        }
    }
}
private void Update(ActivityTypeModel record)
{
    var ActivityTypeEntity = Context.ActivityTypes.Find(record.Id.Value);
    ActivityTypeEntity.Description = record.Description;
}
    }
