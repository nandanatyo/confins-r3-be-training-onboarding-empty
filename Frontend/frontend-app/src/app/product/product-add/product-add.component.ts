import { Component, OnInit } from '@angular/core';
import { ProductComponent } from '../product.component';
import { NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { CategoriesResObj } from '../../../model/categories-res.obj';

@Component({
  selector: 'app-product-add',
  templateUrl: './product-add.component.html',
  styleUrls: ['./product-add.component.css']
})

export class ProductAddComponent implements OnInit {
  listCategories: CategoriesResObj[] = [];
  productCode: string = '';
  productName: string = '';
  price: number = 0.0;
  categoryId: number | null = null;
  categoryName: string = '';
  isParent: boolean = false;
  parentId: number = 0;

  constructor(private productService: ProductComponent, private router: Router) { }

  ngOnInit() {
    this.productService.getAllCategories().subscribe(
      (response) => {
        if (response && response.ListCategoryByCategoryIdObj) {
          this.listCategories = response.ListCategoryByCategoryIdObj;
          this.listCategories = this.listCategories.filter(category => category.IsParent == false);
          console.log('Categories loaded:', this.listCategories);
          
        } else {
          console.error('No categories found in response');
        }
      },
      (error) => {
        console.error('Error loading categories:', error);
      }
    );

  }

  onAddProduct(form: NgForm): void {
    //Check Per item
    console.log('ProductCode:', this.productCode);
    console.log('ProductName:', this.productName);
    console.log('Price:', this.price);
    console.log('CategoryId:', this.categoryId);
    console.log('CategoryId Type:', typeof this.categoryId);
    
    //Check khusus si categoryId
    if (this.categoryId === null) {
      console.error('Category id is invalid');
      alert('Please select a valid Category id');
      return; 
    }
    
    //Untuk Nambahin Product
    this.productService.addProduct(this.productCode, this.productName, this.price, this.categoryId).subscribe(
      response => {
        console.log('Product added successfully', response);

        this.router.navigate(['/']);
      },
      error => {
        console.error('Error adding product:', error);
        alert('Failed to add product');
      }
    );
  }

}
