import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login';
import { StudentComponent } from './components/student/student';

export const routes: Routes = [
  { path: '', component: LoginComponent },
  { path: 'students', component: StudentComponent }
];