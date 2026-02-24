using System;
using FreeSql.Aop;
using PrinterCommon.Models.DbModel;

namespace PrinterUtility.Db.Extent;

public static class DbConfigWithBaseEntity
{
    public static IFreeSql WithBaseEntityAop(this IFreeSql freeSql)
    {
        freeSql.Aop.AuditValue += (s, e) =>
        {
            var entityType = e.Object?.GetType();
            if (entityType == null) return;

            // 递归检查是否继承自 BaseEntity<TId>
            bool IsBaseEntityType(Type type)
            {
                while (type != null && type != typeof(object))
                {
                    if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(BaseEntity<>))
                        return true;
                    type = type.BaseType;
                }

                return false;
            }

            // 检查当前类型是否是 BaseEntity<TId> 的派生类
            if (!IsBaseEntityType(entityType)) return;
            // dynamic 处理泛型 BaseEntity
            dynamic entity = e.Object;
            var currentTime = DateTime.Now;

            switch (e.AuditValueType)
            {
                // 根据操作类型更新时间
                case AuditValueType.Insert:
                    entity.CreateTime = currentTime;
                    entity.UpdateTime = currentTime;
                    break;
                case AuditValueType.Update:
                case AuditValueType.InsertOrUpdate:
                    entity.UpdateTime = currentTime;
                    break;
            }
        };
        //伪删除
        freeSql.GlobalFilter.Apply<BaseEntity<object>>("Deleted", a => a.Deleted == false);
        return freeSql;
    }
}