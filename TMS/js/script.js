// autocomplet : this function will be executed every time we change the text
function autocomplet() {
    var min_length = 0; // min caracters to display the autocomplete
    var keyword = $('#CustomerID').val();
    if (keyword.length >= min_length) {
        $.ajax({
            url: 'addorder.php',
            type: 'POST',
            data: {keyword: keyword},
            success: function (data) {
                $('#cus_list_id').show();
                $('#cus_list_id').html(data);
            }
        });
    } else {
        $('#cus_list_id').hide();
    }
}

/**
 * Show Products on blur of order
 */
function showProducts() {
    var pid = $('input[name=customername]').val();
    $.ajax({
        url: 'include/functions.php',
        type: 'POST',
        data: {product: pid, 'key' : 'show_prodcut'},
        success: function (data) {
            data = JSON.parse(data);
            //console.log(data);
            var html = '';
           for(i in data){
               html += '<input type="text" name="productname" placeholder="Product Name" value='+data[i].ProductId+'><br/>'+
               '<input type="text" name="productqnty" placeholder="Product Quantity" value='+data[i].Quantity+'><br/>'
           }
           $('#product_info').html(html);
           
        }
        
    });
}

// set_item : this function will be executed when we select an item
function set_item(item) {
    // change input value
    $('#CustomerID').val(item);
    // hide proposition list
    $('#cus_list_id').hide();
}