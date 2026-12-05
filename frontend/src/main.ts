import { registerLocaleData } from '@angular/common';
import localeBs from '@angular/common/locales/bs-Latn';
import { platformBrowser } from '@angular/platform-browser';
import { AppModule } from './app/app.module';

registerLocaleData(localeBs);

platformBrowser()
  .bootstrapModule(AppModule)
  .catch((err: unknown) => console.error(err));
