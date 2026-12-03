! Venti di marea HWM14 (solo parte quieta, ap<0) su una griglia europea di quadrati Maidenhead (1 x 2 gradi),
! per lo studio di fattibilita' della previsione Es di E-LAYER ANALYZER. Uscita: real(4) in ordine
! quadrato (lat 30.5..61.5, lon -19..43), giorno (121..261 ogni 5), ora UT (0..23.5 ogni 0.5), quota (95..125 km ogni 5), (v, u).
program griglia
  use hwm14_module
  implicit none
  integer :: ila, ilo, id, it, ia, iyd
  real(4) :: glat, glon, sec, alt, stl, ap(2), w(2), ut
  open(10, file='hwm14_griglia.bin', access='stream', form='unformatted', status='replace')
  ap = -1.0
  do ila = 0, 31
    glat = 30.5 + ila
    do ilo = 0, 31
      glon = -19.0 + 2.0 * ilo
      do id = 121, 261, 5
        iyd = 26000 + id
        do it = 0, 47
          ut = 0.5 * it; sec = ut * 3600.0
          stl = modulo(ut + glon / 15.0, 24.0)
          do ia = 0, 6
            alt = 95.0 + 5.0 * ia
            call hwm14(iyd, sec, alt, glat, glon, stl, 150.0, 150.0, ap, w)
            write(10) w(1), w(2)
          end do
        end do
      end do
    end do
    print *, 'lat', glat
  end do
  close(10)
end program griglia
