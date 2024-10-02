using System;
using Services.Models;

namespace PostgresqlDataAccess.DbModels.DbModelConverters
{
	public class AimConverter
	{
        public static AimDbModel ConvertToDbModel(Aim aim)
        {
            return new AimDbModel(
                id: aim.Id,
                projectId: aim.ProjectId,
                start: aim.Start,
                end: aim.End,
                limit: aim.Limit,
                isRequired: aim.IsRequired);
        }


        public static Aim ConvertFromDbModel(AimDbModel aim)
        {
            return new Aim(
                id: aim.Id,
                projectId: aim.ProjectId,
                start: aim.Start,
                end: aim.End,
                limit: aim.Limit,
                isRequired: aim.IsRequired);
        }
    }
}

