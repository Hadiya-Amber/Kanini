import { Routes } from '@angular/router';
import { Home } from './components/home/home';
import { Login } from './components/auth/login/login';
import { Register } from './components/auth/register/register';
import { Medicines } from './components/medicines/medicines';
import { Categories } from './components/categories/categories';
import { Prescriptions } from './components/prescriptions/prescriptions';
import { Orders } from './components/orders/orders';
import { Cart } from './components/cart/cart';
import { Addresses } from './components/addresses/addresses';
import { Dashboard } from './components/admin/dashboard/dashboard';
import { Users } from './components/admin/users/users';
import { EditUser } from './components/admin/users/edit-user';
import { AdminMedicines } from './components/admin/medicines/medicines';
import { EditMedicine } from './components/admin/medicines/edit-medicine';
import { AdminCategories } from './components/admin/categories/categories';
import { EditCategory } from './components/admin/categories/edit-category';
import { AuditLogs } from './components/admin/audit-logs/audit-logs';
import { AdminPrescriptions } from './components/admin/prescriptions/prescriptions';
import { AdminOrders } from './components/admin/orders/orders';
import { Profile } from './components/profile/profile';
import { authGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';
import { guestGuard } from './guards/guest.guard';
import { UserRole } from './models';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'home', component: Home },
  { path: 'login', component: Login, canActivate: [guestGuard] },
  { path: 'register', component: Register, canActivate: [guestGuard] },
  { path: 'medicines', component: Medicines },
  { path: 'categories', component: Categories },
  { path: 'prescriptions', component: Prescriptions, canActivate: [authGuard] },
  { path: 'orders', component: Orders, canActivate: [authGuard] },
  { path: 'cart', component: Cart },
  { path: 'addresses', component: Addresses, canActivate: [authGuard] },
  { path: 'profile', component: Profile, canActivate: [authGuard] },
  { path: 'admin/dashboard', component: Dashboard, canActivate: [roleGuard([UserRole.Admin])] },
  { path: 'admin/users', component: Users, canActivate: [roleGuard([UserRole.Admin])] },
  { path: 'admin/users/edit/:id', component: EditUser, canActivate: [roleGuard([UserRole.Admin])] },
  { path: 'admin/medicines', component: AdminMedicines, canActivate: [roleGuard([UserRole.Admin])] },
  { path: 'admin/medicines/edit/:id', component: EditMedicine, canActivate: [roleGuard([UserRole.Admin])] },
  { path: 'admin/categories', component: AdminCategories, canActivate: [roleGuard([UserRole.Admin])] },
  { path: 'admin/categories/edit/:id', component: EditCategory, canActivate: [roleGuard([UserRole.Admin])] },
  { path: 'admin/prescriptions', component: AdminPrescriptions, canActivate: [roleGuard([UserRole.Admin, UserRole.Pharmacist])] },
  { path: 'admin/orders', component: AdminOrders, canActivate: [roleGuard([UserRole.Admin])] },
  { path: 'admin/audit-logs', component: AuditLogs, canActivate: [roleGuard([UserRole.Admin])] },
  { path: '**', redirectTo: '' }
];
