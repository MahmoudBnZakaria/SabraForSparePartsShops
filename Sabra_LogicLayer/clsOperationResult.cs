using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sabra.LogicLayer
{


        /// <summary>
        /// نوع الفشل: قبل كده كل الأخطاء كانت بترجع كنص واحد، فالشاشة ما كانتش
        /// تعرف تعرض «أعد المحاولة» ولا تقول للمستخدم يصحح بياناته.
        /// </summary>
        public enum FailureKind
        {
            None = 0,

            /// <summary>مشكلة بيانات من المستخدم (تحقق/خانة ناقصة).</summary>
            Validation = 1,

            /// <summary>مشكلة اتصال/داتابيز — إعادة المحاولة ممكنة.</summary>
            Connection = 2,

            /// <summary>الصلاحيات.</summary>
            Permission = 3,

            /// <summary>العنصر مش موجود.</summary>
            NotFound = 4,

            /// <summary>خطأ غير متوقع.</summary>
            Unexpected = 5
        }

        public class OperationResult
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public int NewID { get; set; }

            public FailureKind FailureKind { get; set; } = FailureKind.None;

            /// <summary>الشاشة تعرض زرار «إعادة المحاولة»؟</summary>
            public bool CanRetry => !Success &&
                (FailureKind == FailureKind.Connection || FailureKind == FailureKind.Unexpected);

            public static OperationResult Ok(string message = "تمت العملية بنجاح", int newID = 0)
                => new OperationResult { Success = true, Message = message, NewID = newID };

            public static OperationResult Fail(string message, FailureKind kind = FailureKind.Validation)
                => new OperationResult { Success = false, Message = message, FailureKind = kind };
        }

        public class OperationResult<T> : OperationResult
        {
            public T Data { get; set; }

            public static OperationResult<T> Ok(T data, string message = "تمت العملية بنجاح")
                => new OperationResult<T> { Success = true, Message = message, Data = data };

            public new static OperationResult<T> Fail(string message, FailureKind kind = FailureKind.Validation)
                => new OperationResult<T> { Success = false, Message = message, FailureKind = kind };
        }

    }
