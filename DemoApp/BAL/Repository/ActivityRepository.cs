using DemoApp.BAL.Models;
using DemoApp.BAL.Repository;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Contexts;

public class ActivityRepository : Repository
{
    public List<ActivityModel> Get()
    {
        return Context.Activities
            .Select(x => new ActivityModel
            {
                Id = x.Id,
                Description = x.Description,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                CustomerId = x.CustomerId,
                ActivityTypeId = x.ActivityTypeId,
                Customer = x.Customer.Name,
                ActivityType = x.ActivityType.Description
            })
            .OrderBy(x => x.Description)
            .ToList();
    }
    public List<ActivityModel> GetByCriteria(ActivityCriteria criteria)
    {
        var query = Context.Activities.AsQueryable();

        if (criteria.StartDate != default(DateTime))
        {
            query = query.Where(x => x.StartDate >= criteria.StartDate);
        }
        if (criteria.EndDate != default(DateTime))
        {
            query = query.Where(x => x.EndDate <= criteria.EndDate);
        }

        return query
            .Select(x => new ActivityModel
            {
                Id = x.Id,
                Description = x.Description,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                CustomerId = x.CustomerId,
                ActivityTypeId = x.ActivityTypeId,
                Customer = x.Customer.Name,
                ActivityType = x.ActivityType.Description
            })
            .OrderBy(x => x.StartDate)
            .ToList();
    }

}