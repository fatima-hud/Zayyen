using Zayyen.Application.Dto.DeliverySettings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Core.Helping
 {
    public static class DeliveryFeeCalculator
     {
        //مسافةبيننقطتينبالكيلومتر
        public static double Haversine(double lat1, double lon1, double lat2, double lon2)
         {
            const double R = 6371.0;
            double dLat = (lat2 - lat1) * Math.PI / 180, dLon = (lon2 - lon1) * Math.PI / 180;
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
             + Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180)
             * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }
        //طولالرحلة:السائقبيبدأمنأبعدمتجر،بيمرعلىالباقي(الأقربفالأقرب)،وبينتهيعندالزبون
        public static double TripKm(IReadOnlyList <GeoPoint > stores, GeoPoint customer)
         {
            if (stores.Count == 0) return 0;
            var remaining = stores.ToList();
            var current = remaining
            .OrderByDescending(s => Haversine(s.Lat, s.Lng, customer.Lat, customer.Lng))
            .First();
            remaining.Remove(current);
            double total = 0;
            while (remaining.Count >0)
             {
                var next = remaining
                .OrderBy(s => Haversine(current.Lat, current.Lng, s.Lat, s.Lng))
                .First();
                total += Haversine(current.Lat, current.Lng, next.Lat, next.Lng);
                remaining.Remove(next);
                current = next;
            }
            total += Haversine(current.Lat, current.Lng, customer.Lat, customer.Lng);
            return total;
        }
        public static decimal Fee(double tripKm, int storesCount, DeliveryOptions o)
         {
            var extraStores = Math.Max(0, storesCount - 1);
            var raw = o.BaseFee
             + o.PricePerKm * (decimal) tripKm
             + o.ExtraStoreFee * extraStores;
            var fee = Math.Max(o.MinimumFee, raw);
            return Math.Ceiling(fee / 10m) * 10m;
            //تقريبلأقرب500ليرة
        }
    }
}
