import 'zone.js'; // 👈 En üstte mutlaka olmalı dediğimiz satır
import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';

bootstrapApplication(App, appConfig)
  .catch((err) => console.error(err));