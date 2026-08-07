using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnowChico.ToolKit.Helpers
{
    public static class EF6DatabaseContext
    {
        //public static DbContext GetDbContextFromEntity(object entity)
        //{
        //    var object_context = GetObjectContextFromEntity(entity);

        //    if (object_context == null)
        //        return null;

        //    return new DbContext(object_context);
        //}

        //private static ObjectContext GetObjectContextFromEntity(object entity)
        //{
        //    var field = entity.GetType().GetField("_entityWrapper");

        //    if (field == null)
        //        return null;

        //    var wrapper = field.GetValue(entity);
        //    var property = wrapper.GetType().GetProperty("Context");
        //    var context = (ObjectContext)property.GetValue(wrapper, null);

        //    return context;
        //}
    }
}
////public static DbContext GetDbContextFromEntity(this object entity)
//        //{
//        //    var object_context = entity?.GetContext();

//        //    if (object_context == null || object_context.TransactionHandler == null)
//        //        return null;

//        //    return object_context.TransactionHandler.DbContext;
//        //}


//        public static ObjectContext GetContext(this object entity)
//        {
//            return GetContext((IEntityWithRelationships)entity);
//        }

//        public static ObjectContext GetContext(this IEntityWithRelationships entity)
//        {
//            if (entity == null)
//                throw new ArgumentNullException("entity");

//            var relationshipManager = entity.RelationshipManager;
//            var relatedEnd = relationshipManager.GetAllRelatedEnds().FirstOrDefault();

//            if (relatedEnd == null)
//                throw new Exception("No relationships found");

//            var query = relatedEnd.CreateSourceQuery() as ObjectQuery;
//            if (query == null)
//                throw new Exception("The Entity is Detached");

//            return query.Context;
//        }

//        private static ObjectContext GetObjectContextFromEntity(object entity)
//        {
//            var field = entity.GetType().GetField("_entityWrapper");

//            if (field == null)
//                return null;

//            var wrapper = field.GetValue(entity);
//            var property = wrapper.GetType().GetProperty("Context");
//            var context = (ObjectContext)property.GetValue(wrapper, null);

//            return context;
//        }


//        //public static DbContext GetDbContextFromEntity(object entity)
//        //{
//        //    var object_context = GetObjectContextFromEntity(entity);

//        //    if (object_context == null || object_context.TransactionHandler == null)
//        //        return null;

//        //    return object_context.TransactionHandler.DbContext;
//        //}