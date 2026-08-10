import { Injectable } from '@angular/core';
import Swal from 'sweetalert2';

@Injectable({
  providedIn: 'root'
})
export class AlertService {

  success(message: string, title: string = 'Başarılı'): Promise<any> {
    return Swal.fire({
      icon: 'success',
      title,
      text: message,
      confirmButtonColor: '#3a0ccf',
      timer: 2000,
      timerProgressBar: true
    });
  }

  error(message: string, title: string = 'Hata'): Promise<any> {
    return Swal.fire({
      icon: 'error',
      title,
      text: message,
      confirmButtonColor: '#3a0ccf'
    });
  }

  info(message: string, title: string = 'Bilgi'): Promise<any> {
    return Swal.fire({
      icon: 'info',
      title,
      text: message,
      confirmButtonColor: '#3a0ccf'
    });
  }


  async confirm(message: string, title: string = 'Emin misiniz?'): Promise<boolean> {
    const result = await Swal.fire({
      icon: 'warning',
      title,
      text: message,
      showCancelButton: true,
      confirmButtonText: 'Evet',
      cancelButtonText: 'Vazgeç',
      confirmButtonColor: '#3a0ccf',
      cancelButtonColor: '#94a3b8'
    });
    return result.isConfirmed;
  }
}