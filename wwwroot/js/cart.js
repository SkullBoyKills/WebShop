// Cart functionality
function loadHeaderCart() {
    $("#miniCart").load("/AjaxContent/HeaderCart");
}

function loadNumberCart() {
    $("#numberCart").load("/AjaxContent/NumberCart");
}

function addToCart(productId, amount) {
    return $.ajax({
        url: '/api/cart/add',
        type: "POST",
        dataType: "JSON",
        data: {
            productID: productId,
            amount: amount || 1
        }
    });
}

function updateCart(productId, amount) {
    return $.ajax({
        url: '/api/cart/update',
        type: "POST",
        dataType: "JSON",
        data: {
            productId: productId,
            amount: amount
        }
    });
}

function removeFromCart(productId) {
    return $.ajax({
        url: '/api/cart/remove',
        type: "POST",
        dataType: "JSON",
        data: {
            productID: productId
        }
    });
}

function applyCoupon(code) {
    return $.ajax({
        url: '/api/cart/applycoupon',
        type: "POST",
        dataType: "JSON",
        data: {
            code: code
        }
    });
}

function clearCart() {
    return $.ajax({
        url: '/api/cart/clear',
        type: "POST",
        dataType: "JSON"
    });
}

// Global cart update function
function updateCartDisplay() {
    loadHeaderCart();
    loadNumberCart();
}

// Global add to cart handler
$(document).on('click', '.add-to-cart-btn', function(e) {
    e.preventDefault();
    
    var productId = $(this).data('product-id');
    var amount = $(this).data('amount') || 1;
    
    if (!productId) {
        alert('Không thể xác định sản phẩm!');
        return;
    }
    
    addToCart(productId, amount)
        .done(function(response) {
            if (response.success) {
                updateCartDisplay();
                // Show success message
                if (typeof toastr !== 'undefined') {
                    toastr.success('Đã thêm sản phẩm vào giỏ hàng!');
                } else {
                    alert('Đã thêm sản phẩm vào giỏ hàng!');
                }
            } else {
                alert(response.message || 'Có lỗi xảy ra khi thêm sản phẩm vào giỏ hàng!');
            }
        })
        .fail(function(xhr) {
            console.error('Error adding to cart:', xhr);
            alert('Có lỗi xảy ra khi thêm sản phẩm vào giỏ hàng!');
        });
});
