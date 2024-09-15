using System;
using Services.Models;

namespace DataAccess.DbModels.DbModelConverters
{
    public static class RecordConverter
    {
        public static RecordDbModel ConvertToDbModel(Record record)
        {
            return new RecordDbModel(
                id: record.Id,
                userId: record.UserId,
                projectId: record.ProjectId,
                categoryId: record.CategoryId,
                sum: record.Sum,
                date: record.Date,
                note: record.Note);
        }


        public static Record ConvertFromDbModel(RecordDbModel record)
        {
            return new Record(
                id: record.Id,
                userId: record.UserId,
                projectId: record.ProjectId,
                categoryId: record.CategoryId,
                sum: record.Sum,
                date: record.Date,
                note: record.Note);
        }
    }
}

