$(() => {
    const grouid = $("#groupid");
    const groupname = $("#groupname");
    const groupstate = $("#groupstate");
    const groupdesc = $("#groupdesc");

    $("#AddNewOrder").click(() => {

        const orderdata = {
            "taskeCode": "202506122217XUANHUA",
            "taskTypeID": 1,
            "groupID": 2,
            "productTypeID": 7,
            "orderByNumber": "253 -KF38341SL item 6-5"
        }
        $.ajax({
            type: "POST",
            url: "http://localhost:5267/api/OrderList/AddNewOrder",
            data: JSON.stringify(orderdata),
            dataType: "text",
            contentType: "application/json",
            success: function (response) {
                console.log(response);
            }
        });
    });

    $.ajax({
        type: "GET",
        url: "http://localhost:5267/api/OrderList/GetOrders",
        dataType: "json",
        contentType: "application/json",
        success: function (response) {
            let trs = "";
            response.forEach(item => {
                trs += `
                    <tr>
                        <td>${item.taskeCode}</td>
                        <td>${item.taskTypeID}</td>
                        <td>${item.groupID}</td>
                        <td>${item.productTypeID}</td>
                        <td>${item.orderByNumber}</td>
                        <td>
                            <a href='javascript:del("${item.taskeCode}")'>删除</a>
                            <a href='javascript:editorder("${item.taskeCode}")'>编辑</a>
                        </td>
                    </tr>
                `
            });

            $("#ordertable tbody").html(trs);
        }
    })
})

function del(taskcode) {
    $.ajax({
        type: "DELETE",
        url: `http://localhost:5267/api/OrderList/DelOrder?taskcode=${taskcode}`,
        dataType: "json",
        contentType: "application/json",
        success: function (response) {
            if (response != 0) {
                location.reload();
            }
        }
    });
    // console.log(`http://localhost:5267/api/OrderList/DelOrder?taskcode=${taskcode}`);
}
function editorder(taskcode) {
    $.ajax({
        type: "GET",
        url: `http://localhost:5267/api/OrderList/GetOneOrder?taskcode=${taskcode}`,
        dataType: "json",
        contentType: "application/json",
        success: function (response) {
            let trs = "";
            trs += `
                <tr data-taskcode="${response[0].taskeCode}">
                    <td>${response[0].taskeCode}</td>
                    <td><input type="text" data-field="taskTypeID" value="${response[0].taskTypeID}"/></td>
                    <td><input type="text" data-field="groupID" value="${response[0].groupID}"/></td>
                    <td><input type="text" data-field="productTypeID" value="${response[0].productTypeID}"/></td>
                    <td><input type="text" data-field="orderByNumber" value="${response[0].orderByNumber}"/></td>
                    <td>
                        <a href='javascript:updateorder("${response[0].taskeCode}")'>更新</a>
                        <a href='javascript:exitorder()'>退出</a>
                    </td>
                </tr>
            `

            $("#ordertable tbody").html(trs);
        }
    })
}

function updateorder(taskcode) {
    const $tr = $(`tr[data-taskcode="${taskcode}"]`);
    const updatedData = {
        taskeCode: taskcode,
        taskTypeID: $tr.find('input[data-field="taskTypeID"]').val(),
        groupID: $tr.find('input[data-field="groupID"]').val(),
        productTypeID: $tr.find('input[data-field="productTypeID"]').val(),
        orderByNumber: $tr.find('input[data-field="orderByNumber"]').val()
    };

    console.log("更新的数据：", updatedData);
    $.ajax({
        type: "PUT",
        url: "http://localhost:5267/api/OrderList/UpdateOrder",
        data: JSON.stringify(updatedData),
        dataType: "json",
        contentType: "application/json",
        success: function (response) {
            console.log(response)
            // 更新完成后恢复到编辑之前的状态
            if (response == 1) {
                $.ajax({
                    type: "GET",
                    url: `http://localhost:5267/api/OrderList/GetOneOrder?taskcode=${taskcode}`,
                    dataType: "json",
                    contentType: "application/json",
                    success: function (response) {
                        let trs = "";
                        trs += `
                        <tr>
                            <td>${updatedData.taskeCode}</td>
                            <td>${updatedData.taskTypeID}</td>
                            <td>${updatedData.groupID}</td>
                            <td>${updatedData.productTypeID}</td>
                            <td>${updatedData.orderByNumber}</td>
                            <td>
                                <a href='javascript:del("${updatedData.taskeCode}")'>删除</a>
                                <a href='javascript:editorder("${updatedData.taskeCode}")'>编辑</a>
                                <a href='javascript:exitorder()'>退出</a>
                            </td>
                        </tr>
                    `

                        $("#ordertable tbody").html(trs);
                    }
                })
            }
        }
    });
}
function exitorder() {
    location.reload()
}