import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CarService } from '../../services/car.service';
import { AuthService } from '../../services/auth.service';
import { Car, CreateCar } from '../../models/car.model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-car-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './car-list.component.html',
  styleUrls: ['./car-list.component.css']
})
export class CarListComponent implements OnInit {
  cars: Car[] = [];
  isAdmin = false;
  showAddForm = false;
  showEditForm = false;
  newCar: CreateCar = { make: '', model: '', year: '' };
  editCar: Car = { carId: 0, make: '', model: '', year: '' };

  constructor(private carService: CarService, private authService: AuthService, private router: Router, private cdr : ChangeDetectorRef) {
    this.isAdmin = this.authService.isAdmin();
  }

  ngOnInit(): void {
    this.carService.getAll().subscribe(data => {
      this.cars = data;
      this.cdr.detectChanges();
    });
  }
  
  add() {
    console.log(this.newCar);
    this.carService.addCar(this.newCar).subscribe(() => {
      this.ngOnInit();
      this.showAddForm = false;
      this.newCar = { make: '', model: '', year: '' };
    });
  }

  startEdit(car: Car) {
    this.editCar = { ...car };
    this.showEditForm = true;
  }

  updateCar() {
    this.carService.updateCar(this.editCar.carId, this.editCar).subscribe(() => {
      this.ngOnInit();
      this.showEditForm = false;
    });
  }

  deleteCar(id: number) {
    if (confirm('Are you sure?')) {
      this.carService.deleteCar(id).subscribe(() => {
        this.ngOnInit();
      });
    }
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}