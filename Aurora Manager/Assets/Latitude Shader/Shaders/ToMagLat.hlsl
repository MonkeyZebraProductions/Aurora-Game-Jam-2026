#ifndef TOMAGLAT_INCLUDED
#define TOMAGLAT_INCLUDED

void ToLatMag_float(float Latitude, float Longitude, float NothPoleLat, float NorthPoleLong , out float Maglat )
{
    Maglat = (sin(Latitude) * sin(NothPoleLat)) + (cos(Latitude) * cos(NothPoleLat) * cos(Longitude - NorthPoleLong));
}

#endif  //TOMAGLAT_INCLUDED