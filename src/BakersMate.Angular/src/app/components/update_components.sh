#!/bin/bash

# Update import statements
find . -name "*.component.ts" -exec sed -i "s|import { AuthService } from '../../services/auth.service';|import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';|g" {} \;
find . -name "*.component.ts" -exec sed -i "s|import { OrderService } from '../../services/order.service';||g" {} \;
find . -name "*.component.ts" -exec sed -i "s|import { ProductService } from '../../services/product.service';||g" {} \;
find . -name "*.component.ts" -exec sed -i "s|import { CapacityService } from '../../services/capacity.service';||g" {} \;

# Update constructor injections - replace individual services with sdk
find . -name "*.component.ts" -exec sed -i "s|private authService: AuthService|private sdk: KotlinSdkService|g" {} \;
find . -name "*.component.ts" -exec sed -i "s|private orderService: OrderService,|// private orderService: OrderService,|g" {} \;
find . -name "*.component.ts" -exec sed -i "s|private productService: ProductService,|// private productService: ProductService,|g" {} \;
find . -name "*.component.ts" -exec sed -i "s|private capacityService: CapacityService,|// private capacityService: CapacityService,|g" {} \;

# Update service calls to use SDK
find . -name "*.component.ts" -exec sed -i "s|this\.authService\.|this.sdk.auth.|g" {} \;
find . -name "*.component.ts" -exec sed -i "s|this\.orderService\.|this.sdk.orders.|g" {} \;
find . -name "*.component.ts" -exec sed -i "s|this\.productService\.|this.sdk.products.|g" {} \;
find . -name "*.component.ts" -exec sed -i "s|this\.capacityService\.|this.sdk.capacity.|g" {} \;

echo "Components updated!"
