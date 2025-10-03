import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { ProductComponent } from '../product.component';
import { ProductEditComponent } from '../product-edit/product-edit.component';

@Component({
  selector: 'app-get-product',
  templateUrl: './get-product.component.html',
  styleUrls: ['./get-product.component.css']
})
export class GetProductComponent implements OnInit {

  products: any[] = [];
  error: string = '';

  constructor(private productService: ProductComponent) { }

  ngOnInit(): void {
    console.log('ngOnInit called');
    this.loadProducts();
  }

  // Get
  loadProducts(): void {
    this.productService.getAllProducts().subscribe(
      (response) => {
        this.products = response.ListProductByCategoryIdObj;
        this.error = '';

        this.products.forEach(product => {
          this.getParentCategory(product);
        });
      },
      (error) => {
        console.error('Error Get Product', error);
        alert('Failed to retrieve Product.');
      }
    );
  }

  getSubCategory(product: any): string {
    return product.CategoryName;
  }

  getParentCategory(product: any): void {
    if (product.ParentId) {
      this.productService.getCategoryById(product.ParentId).subscribe(
        (response) => {
          product.ParentCategoryName = response.CategoryName;
        },
        (error) => {
          console.error('Error loading:', error);
          product.ParentCategoryName = 'Error';
        }
      );
    }
  }

  // Delete
  onDeleteProduct(productCode: string): void {
    if (productCode.trim()) { // If not empty
      this.productService.deleteProduct(productCode).subscribe(
        response => {
          console.log('Product deleted successfully', response);
          this.products = this.products.filter(product => product.ProductCode !== productCode);
        },
        error => {
          console.error('Error deleting Product', error);
          alert('Failed to delete Product.');
        }
      );
    }
  }

}
