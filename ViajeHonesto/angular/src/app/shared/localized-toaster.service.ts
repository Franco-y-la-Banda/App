import { Injectable } from '@angular/core';
import { ToasterService } from '@abp/ng.theme.shared';

// ABP muestra los toasts con el título literal "Success" (sin clave de localización),
// por eso siempre se ve en inglés. Interceptamos ese título y lo reemplazamos
// por nuestra clave, que el propio toast traduce al mostrarse.
@Injectable()
export class LocalizedToasterService extends ToasterService {
  override show(...args: Parameters<ToasterService['show']>) {
    const [message, title, severity, options] = args;
    return super.show(message, this.localizeTitle(title, severity), severity, options);
  }

  private localizeTitle(
    title: Parameters<ToasterService['show']>[1],
    severity?: Parameters<ToasterService['show']>[2],
  ): Parameters<ToasterService['show']>[1] {
    if (!title) {
      switch (severity) {
        case 'error':
          return '::Profile:ErrorTitle';
        case 'warning':
          return '::Profile:WarningTitle';
        case 'info':
          return '::Profile:InfoTitle';
        default:
          return '::Profile:SuccessTitle';
      }
    }

    if (typeof title !== 'string') {
      return title;
    }

    switch (title) {
      case 'Success':
        return '::Profile:SuccessTitle';
      case 'Error':
        return '::Profile:ErrorTitle';
      case 'Warning':
        return '::Profile:WarningTitle';
      case 'Info':
        return '::Profile:InfoTitle';
      default:
        return title;
    }
  }
}
