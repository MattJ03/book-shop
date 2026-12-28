<template>
    <div class="container">
        <div class="book-info">
            <div class="book-field">
                <span class="author-heading">Title:</span>
                <span class="author-heading"> {{  props.book.title }}</span>
            </div>
            <div class="book-field">
            <span class="author-heading">Author: </span>
            <span class="author-heading"> {{  props.book?.author }}</span>
            </div>
            <div class="more-info-row">

            </div>
    </div>
    </div>
</template>
<script setup>
import { ref, reactive, computed } from 'vue';

const props = defineProps({
    book: {
        type: Object,
        require: true,
    },
});

</script>
<style scoped>
.container {
    display: flex;
    width: 70%;
    flex-direction: column;
    height: 300px;
    background-color: #8F7258;
    border-radius: 12px;
}
.book-info {
    display: flex;
    flex-direction: column;
    gap: 40px;
    color: #ffffffff;
   
    margin-top: 60px;
}
.details-row {
    display: flex;
    flex-direction: row;
    gap: 30px;
}
.book-field {
    display: flex;
    background-color: #ffffffff;
    flex-direction: column;
    gap: 3px;
    width: 80;
    border-radius: 8px;
    padding-left: 12px;
    z-index: 0;
    
}
.author-heading {
    z-index: 1;
    color: #8F7258;
    font-size: 16px;
}
.more-info-row {
    display: flex;
    flex-direction: row;
    gap: 15px;
}
.more-info-row {
    padding-left: 12px;
}
</style>